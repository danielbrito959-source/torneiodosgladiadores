using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.InteropServices.JavaScript;
using System.Security.Claims;
using System.Text.Json;
using System.Xml.Linq;
using Torneio_dos_Gladiadores.DB;
using Torneio_dos_Gladiadores.Models;
using TorneioGladiadores.Models;
using static Torneio_dos_Gladiadores.Models.HomeModel;

namespace Torneio_dos_Gladiadores.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly TorneioGladiadoresDB _db;

        public HomeController(ILogger<HomeController> logger, TorneioGladiadoresDB db)
        {
            _logger = logger;
            _db = db;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Formulario()
        {
            HomeModel model = new HomeModel();

            int? activeCup = _db.Torneios.Any(x => x.ACTIVE) ? _db.Torneios.FirstOrDefault(x => x.ACTIVE).ID : null;

            model.Inscricoes = _db.Inscricoes.Where(x => !x.DELETED && x.CUP_ID == activeCup).OrderByDescending(x => x.DATE_REGISTERED).ToList();
            model.ActiveCup = activeCup != null;
            model.CUP_ID = (activeCup != null ? activeCup.Value : 1);
            model.InscricoesOpen = false;
            model.OnlySubs = true;
            model.CUP_ID_ROMANO = null;

            if (activeCup != null)
            {
                Torneios torneio = _db.Torneios.FirstOrDefault(x => x.ACTIVE);

                model.InscricoesOpen = torneio.INSCRICOES;
                model.OnlySubs = torneio.ONLY_SUBS;
                model.CUP_ID_ROMANO = ToRoman(activeCup.Value);

                model.CupName = torneio.NAME;
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PostFormulario(Inscricoes model)
        {
            TempData["Error"] = "false";
            TempData["Message"] = "Inscrição gravada com sucesso!";

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "true";
                TempData["Message"] = "Ocorreu um erro ao gravar a inscrição.";
            }
            else
            {
                try
                {
                    model.DATE_REGISTERED = DateTime.Now;
                    model.CUP_ID = _db.Torneios.Any(x => x.ACTIVE) ? _db.Torneios.FirstOrDefault(x => x.ACTIVE).ID : 1;

                    _db.Inscricoes.Add(model);
                    _db.SaveChanges();
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "true";
                    TempData["Message"] = "Ocorreu um erro ao gravar a inscrição.";
                }
            }

            return RedirectToAction("Formulario");
        }

        [HttpGet]
        public IActionResult Regulamento()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public IActionResult RemoveInscricao(int idInscricao)
        {
            TempData["Error"] = "false";
            TempData["Message"] = "Inscrição removida com sucesso!";

            Inscricoes removeInscricao = _db.Inscricoes.FirstOrDefault(x => x.ID == idInscricao);

            try
            {
                if (removeInscricao != null)
                {
                    removeInscricao.DELETED = true;
                }

                string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                string action = "O user " + userName + " removeu a inscrição do: " + removeInscricao.TWITCH;

                RegisterLogs(action);

                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "true";
                TempData["Message"] = "Ocorreu um erro ao remover a inscrição.";
            }

            return RedirectToAction("Dashboard", "Home");
        }

        [HttpGet]
        public IActionResult TeamBuilder()
        {
            HomeModel model = new HomeModel();

            int activeCup = _db.Torneios.FirstOrDefault(x => x.ACTIVE).ID;

            model.TeamsList = _db.Equipas.Where(x => x.CUP_ID == activeCup).ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult TorneioBracket()
        {
            HomeModel model = new HomeModel();

            int? activeCup = null;

            if(_db.Torneios.Any(x => x.ACTIVE))
            {
                activeCup = _db.Torneios.FirstOrDefault(x => x.ACTIVE).ID;
                model.CupName = _db.Torneios.FirstOrDefault(x => x.ACTIVE).NAME;
                model.ActiveCup = true;
            }

            model.BracketLists = _db.Bracket.Where(x => x.ID_CUP == activeCup).OrderBy(x => x.POSITION).ToList();

            model.CUP_ID = (activeCup == null ? 0 : activeCup.Value);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public IActionResult PostEquipas(List<TeamBuilder> model)
        {
            int activeCup = _db.Torneios.FirstOrDefault(x => x.ACTIVE).ID;

            if (model != null && model.Count > 0)
            {
                TempData["Error"] = "false";
                TempData["Message"] = "Equipas gravas com sucesso!";

                foreach (var item in model)
                {
                    Equipas oldTeam = _db.Equipas.FirstOrDefault(x => x.ID == item.TEAM && x.CUP_ID == activeCup);
                    bool hasTeam = oldTeam != null;

                    try
                    {
                        var top = _db.Inscricoes.FirstOrDefault(x => x.ID == item.TOP && x.CUP_ID == activeCup);
                        var jungler = _db.Inscricoes.FirstOrDefault(x => x.ID == item.JUNGLER && x.CUP_ID == activeCup);
                        var mid = _db.Inscricoes.FirstOrDefault(x => x.ID == item.MID && x.CUP_ID == activeCup);
                        var adc = _db.Inscricoes.FirstOrDefault(x => x.ID == item.ADC && x.CUP_ID == activeCup);
                        var support = _db.Inscricoes.FirstOrDefault(x => x.ID == item.SUPPORT && x.CUP_ID == activeCup);
                        var suplente1 = _db.Inscricoes.FirstOrDefault(x => x.ID == item.SUPLENTE_1 && x.CUP_ID == activeCup);
                        var suplente2 = _db.Inscricoes.FirstOrDefault(x => x.ID == item.SUPLENTE_2 && x.CUP_ID == activeCup);
                        var suplente3 = _db.Inscricoes.FirstOrDefault(x => x.ID == item.SUPLENTE_3 && x.CUP_ID == activeCup);

                        if (hasTeam)
                        {
                            oldTeam.NAME = item.NAME;
                            oldTeam.TAG = item.TAG;

                            string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                            string action = "O user " + userName + " alterou a equipa para: " + JsonSerializer.Serialize(oldTeam);

                            RegisterLogs(action);
                        }
                        else
                        {
                            Equipas newTeam = new Equipas()
                            {
                                ID = item.TEAM,
                                NAME = item.NAME,
                                TAG = item.TAG,
                                TOP = item.TOP,
                                TOP_RANK = top.RANK,
                                TOP_LOL = top.LOL.Replace(" (Fill)", "").Trim() + "#" + top.TAG,
                                TOP_TWITCH = top.TWITCH,
                                TOP_DISCORD = top.DISCORD,
                                JUNGLER = item.JUNGLER,
                                JUNGLER_RANK = jungler.RANK,
                                JUNGLER_LOL = jungler.LOL.Replace(" (Fill)", "").Trim() + "#" + jungler.TAG,
                                JUNGLER_TWITCH = jungler.TWITCH,
                                JUNGLER_DISCORD = jungler.DISCORD,
                                MID = item.MID,
                                MID_RANK = mid.RANK,
                                MID_LOL = mid.LOL.Replace(" (Fill)", "").Trim() + "#" + mid.TAG,
                                MID_TWITCH = mid.TWITCH,
                                MID_DISCORD = mid.DISCORD,
                                ADC = item.ADC,
                                ADC_RANK = adc.RANK,
                                ADC_LOL = adc.LOL.Replace(" (Fill)", "").Trim() + "#" + adc.TAG,
                                ADC_TWITCH = adc.TWITCH,
                                ADC_DISCORD = adc.DISCORD,
                                SUPPORT = item.SUPPORT,
                                SUPPORT_RANK = support.RANK,
                                SUPPORT_LOL = support.LOL.Replace(" (Fill)", "").Trim() + "#" + support.TAG,
                                SUPPORT_TWITCH = support.TWITCH,
                                SUPPORT_DISCORD = support.DISCORD,
                                SUPLENTE_1 = item.SUPLENTE_1,
                                SUPLENTE_1_RANK = (suplente1 != null ? suplente1.RANK : null),
                                SUPLENTE_1_ROLE = item.SUPLENTE_1_ROLE,
                                SUPLENTE_1_LOL = (suplente1 != null ? suplente1.LOL.Replace(" (Fill)", "").Trim() + "#" + suplente1.TAG : null),
                                SUPLENTE_1_TWITCH = (suplente1 != null ? suplente1.TWITCH : null),
                                SUPLENTE_2 = item.SUPLENTE_2,
                                SUPLENTE_2_RANK = (suplente2 != null ? suplente2.RANK : null),
                                SUPLENTE_2_ROLE = item.SUPLENTE_2_ROLE,
                                SUPLENTE_2_LOL = (suplente2 != null ? suplente2.LOL.Replace(" (Fill)", "").Trim() + "#" + suplente2.TAG : null),
                                SUPLENTE_2_TWITCH = (suplente2 != null ? suplente2.TWITCH : null),
                                SUPLENTE_3 = item.SUPLENTE_3,
                                SUPLENTE_3_RANK = (suplente3 != null ? suplente3.RANK : null),
                                SUPLENTE_3_ROLE = item.SUPLENTE_3_ROLE,
                                SUPLENTE_3_LOL = (suplente3 != null ? suplente3.LOL.Replace(" (Fill)", "").Trim() + "#" + suplente3.TAG : null),
                                SUPLENTE_3_TWITCH = (suplente3 != null ? suplente3.TWITCH : null),
                                BRACKET = "WINNER",
                                ROUND = 1,
                                CUP_ID = activeCup
                            };

                            string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                            string action = "O user " + userName + " adicionou a equipa: " + JsonSerializer.Serialize(newTeam);

                            RegisterLogs(action);

                            _db.Equipas.Add(newTeam);
                        }

                        _db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        TempData["Error"] = "true";
                        TempData["Message"] = "Ocorreu um erro ao gravar as equipas.";

                        return RedirectToAction("Index", "Home");
                    }
                }
            }

            var equipas = _db.Equipas.Where(x => x.CUP_ID == activeCup).ToList().OrderBy(x => Guid.NewGuid()).ToList();

            var oldCup = _db.Bracket.FirstOrDefault(x => x.ID_CUP == activeCup);
            bool hasCup = oldCup != null;

            if (equipas != null && equipas.Count > 0 && !hasCup)
            {
                foreach (var item in equipas)
                {
                    int addNumber = 1;
                    string number = _db.Bracket.Any(x => x.ID_CUP == activeCup) ? _db.Bracket.Where(x => x.ID_CUP == activeCup).OrderByDescending(x => x.POSITION).FirstOrDefault().POSITION.Substring(1) : "W1";

                    if (number != "W1")
                    {
                        int.TryParse(number, out addNumber);
                    }

                    Bracket bracket = new Bracket()
                    {
                        ID_CUP = activeCup,
                        TEAM = item.NAME,
                        TEAM_TAG = item.TAG,
                        TEAM_ID = item.ID,
                        POSITION = (number == "W1" ? "W1" : "W" + (addNumber + 1))
                    };

                    _db.Bracket.Add(bracket);
                    _db.SaveChanges();
                }
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult HallFame()
        {
            HomeModel model = new HomeModel();

            model.Torneios = _db.Torneios.Where(x => !x.ACTIVE).ToList();
            model.Equipas = _db.Equipas.ToList();
            model.Brackets = _db.Bracket.ToList();

            return View(model);
        }

        [HttpGet]
        public JsonResult GetInscricoes(string role, string rank, int team, List<int> listaIDs)
        {
            int activeCup = _db.Torneios.Any(x => x.ACTIVE) ? _db.Torneios.FirstOrDefault(x => x.ACTIVE).ID : 1;
            List<Inscricoes> inscricoes = _db.Inscricoes.Where(x => (role != "Role*" ? (x.MAIN_LANE == role || x.SEC_LANE == role || x.SEC_LANE == "Fill") : true) && (rank != "Rank*" ? x.RANK.Contains(rank) : true) && x.CUP_ID == activeCup && !listaIDs.Contains(x.ID) && !x.DELETED).ToList();

            string lol = null;

            if (inscricoes != null && inscricoes.Count > 0)
            {
                foreach (var item in inscricoes)
                {
                    lol += "<a data-role=" + role + " data-team=" + team + " data-lol=" + item.ID + " class='option-form option-lol'>" + item.LOL + (item.MAIN_LANE != role && item.SEC_LANE == "Fill" ? " (Fill)" : null) + "</a>";
                }
            }

            return Json(new { lol = lol });
        }

        [HttpGet]
        public JsonResult GetNicknames(int id)
        {
            Inscricoes player = _db.Inscricoes.FirstOrDefault(x => !x.DELETED && x.ID == id);

            string twitch = null;
            string discord = null;

            if (player != null)
            {
                twitch = player.TWITCH;
                discord = player.DISCORD;
            }

            return Json(new { twitch = twitch, discord = discord });
        }

        [HttpGet]
        public JsonResult GetTeams(string loserPosition, string winnerPosition, string team1, string team2, string finalPos)
        {
            List<Bracket> teams = _db.Bracket.Where(x => x.POSITION == team1 || x.POSITION == team2).ToList();
            string teamsList = null;
            string nextPosition = null;

            Bracket winnerTeam = _db.Bracket.FirstOrDefault(x => x.POSITION == team1);
            Bracket loserTeam = _db.Bracket.FirstOrDefault(x => x.POSITION == team2);

            if (teams != null && teams.Count > 0)
            {
                teamsList = "<div class='append-team'>";

                foreach (var item in teams)
                {
                    teamsList += "<a data-final='" + finalPos + "' data-team='" + item.TEAM_ID + "' data-other='" + (item.POSITION == winnerTeam.POSITION ? loserTeam?.TEAM_ID : winnerTeam.TEAM_ID) + "' data-loser='" + loserPosition + "' data-winner='" + winnerPosition + "' class='add-team-bracket'>" + item.TEAM_TAG + "</a>";
                }

                teamsList += "</div>";
            }

            return Json(new { teamsList = teamsList });
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public JsonResult SaveBracket(SaveBracket model)
        {
            string status = "Ok";

            int activeCup = _db.Torneios.FirstOrDefault(x => x.ACTIVE).ID;

            Bracket oldWinnerTeam = _db.Bracket.FirstOrDefault(x => x.POSITION == model.winnerPos);
            bool isWinnerOld = oldWinnerTeam != null;
            Equipas winnerTeam = _db.Equipas.FirstOrDefault(x => x.ID == model.team);

            string winnerPos = null;
            string winnerTag = null;
            string loserPos = null;
            string loserTag = null;
            string finalPos = null;
            string finalTag = null;

            try
            {
                if (model.finalPos != "F3")
                {
                    if (isWinnerOld)
                    {
                        oldWinnerTeam.TEAM = winnerTeam.NAME;
                        oldWinnerTeam.TEAM_ID = winnerTeam.ID;
                        oldWinnerTeam.TEAM_TAG = winnerTeam.TAG;

                        string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                        string action = "O user " + userName + " alterou a equipa " + winnerTeam.NAME + " para a posição " + oldWinnerTeam.POSITION;

                        RegisterLogs(action);
                    }
                    else
                    {
                        Bracket newTeam = new Bracket()
                        {
                            ID_CUP = activeCup,
                            TEAM = winnerTeam.NAME,
                            TEAM_TAG = winnerTeam.TAG,
                            TEAM_ID = winnerTeam.ID,
                            POSITION = model.winnerPos
                        };

                        _db.Bracket.Add(newTeam);

                        string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                        string action = "O user " + userName + " adicionou a equipa " + winnerTeam.NAME + " para a posição " + model.winnerPos;

                        RegisterLogs(action);
                    }
                }

                if (!string.IsNullOrEmpty(model.finalPos) && model.finalPos != "undefined")
                {
                    Bracket oldFinalTeam = _db.Bracket.FirstOrDefault(x => x.POSITION == model.finalPos);
                    bool isFinalOld = oldFinalTeam != null;
                    Equipas finalTeam = _db.Equipas.FirstOrDefault(x => x.ID == model.team);

                    if (isFinalOld)
                    {
                        oldFinalTeam.TEAM = finalTeam.NAME;
                        oldFinalTeam.TEAM_ID = finalTeam.ID;
                        oldFinalTeam.TEAM_TAG = finalTeam.TAG;

                        string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                        string action = "O user " + userName + " alterou a equipa " + finalTeam.NAME + " para a posição " + oldFinalTeam.POSITION;

                        RegisterLogs(action);
                    }
                    else
                    {
                        Bracket newFinal = new Bracket()
                        {
                            ID_CUP = activeCup,
                            TEAM = finalTeam.NAME,
                            TEAM_TAG = finalTeam.TAG,
                            TEAM_ID = finalTeam.ID,
                            POSITION = model.finalPos
                        };

                        _db.Bracket.Add(newFinal);

                        string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                        string action = "O user " + userName + " adicionou a equipa " + finalTeam.NAME + " para a posição " + model.finalPos;

                        RegisterLogs(action);
                    }

                    if(model.finalPos == "F3")
                    {
                        Torneios torneios = _db.Torneios.FirstOrDefault(x => x.ACTIVE);

                        torneios.WINNER = finalTeam.ID;
                    }

                    finalPos = model.finalPos;
                    finalTag = finalTeam.TAG;
                }

                winnerPos = model.winnerPos;
                winnerTag = winnerTeam.TAG;

                if (!string.IsNullOrEmpty(model.loserPos) && model.loserPos != "undefined")
                {
                    Bracket oldLoserTeam = _db.Bracket.FirstOrDefault(x => x.POSITION == model.loserPos);
                    bool isLoserOld = oldWinnerTeam != null;
                    Equipas loserTeam = _db.Equipas.FirstOrDefault(x => x.ID == model.other);

                    if (isLoserOld)
                    {
                        oldLoserTeam.TEAM = loserTeam.NAME;
                        oldLoserTeam.TEAM_ID = loserTeam.ID;
                        oldLoserTeam.TEAM_TAG = loserTeam.TAG;

                        string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                        string action = "O user " + userName + " alterou a equipa " + loserTeam.NAME + " para a posição " + oldLoserTeam.POSITION;

                        RegisterLogs(action);
                    }
                    else
                    {
                        Bracket newTeam = new Bracket()
                        {
                            ID_CUP = activeCup,
                            TEAM = loserTeam.NAME,
                            TEAM_TAG = loserTeam.TAG,
                            TEAM_ID = loserTeam.ID,
                            POSITION = model.loserPos
                        };

                        _db.Bracket.Add(newTeam);

                        string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                        string action = "O user " + userName + " adicionou a equipa " + loserTeam.NAME + " para a posição " + model.loserPos;

                        RegisterLogs(action);
                    }

                    loserPos = model.loserPos;
                    loserTag = loserTeam.TAG;
                }

                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                status = "Nok";
            }

            return Json(new { status = status, winnerPos = winnerPos, winnerTag = winnerTag, loserPos = loserPos, loserTag = loserTag, finalPos = finalPos, finalTag = finalTag });
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public IActionResult Dashboard()
        {
            HomeModel model = new HomeModel();

            int activeCup = _db.Torneios.Any(x => x.ACTIVE) ? _db.Torneios.FirstOrDefault(x => x.ACTIVE).ID : 1;

            model.CUP_ID = activeCup;
            model.CUP_ID_ROMANO = ToRoman(activeCup);
            model.ActiveCup = _db.Torneios.Any(x => x.ACTIVE);
            model.Inscricoes = _db.Inscricoes.Where(x => !x.DELETED && x.CUP_ID == activeCup).OrderByDescending(x => x.DATE_REGISTERED).ToList();
            model.TeamsList = _db.Equipas.Where(x => x.CUP_ID == activeCup).ToList();
            model.BracketLists = _db.Bracket.Where(x => x.ID_CUP == activeCup).OrderBy(x => x.POSITION).ToList();

            Torneios torneio = _db.Torneios.FirstOrDefault(x => x.ACTIVE);

            if (torneio != null)
            {
                int? mvpID = torneio.MVP;

                if (mvpID != null)
                {
                    model.MVP = _db.Inscricoes.Any(x => x.CUP_ID == activeCup && x.ID == mvpID) ? _db.Inscricoes.FirstOrDefault(x => x.CUP_ID == activeCup && x.ID == mvpID).LOL + "#" + _db.Inscricoes.FirstOrDefault(x => x.CUP_ID == activeCup && x.ID == mvpID).TAG : string.Empty;
                }

                model.MVPList = null;

                if (torneio.WINNER != null)
                {
                    model.MVPList = _db.Equipas.Where(x => x.CUP_ID == activeCup && x.ID == torneio.WINNER).Select(x => new MVPMembers
                    {
                        id_top = x.TOP,
                        name_top = x.TOP_LOL,
                        id_jungler = x.JUNGLER,
                        name_jungler = x.JUNGLER_LOL,
                        id_mid = x.MID,
                        name_mid = x.MID_LOL,
                        id_adc = x.ADC,
                        name_adc = x.ADC_LOL,
                        id_supp = x.SUPPORT,
                        name_supp = x.SUPPORT_LOL,
                        id_sup_1 = x.SUPLENTE_1,
                        name_sup_1 = x.SUPLENTE_1_LOL,
                        id_sup_2 = x.SUPLENTE_2,
                        name_sup_2 = x.SUPLENTE_2_LOL,
                        id_sup_3 = x.SUPLENTE_3,
                        name_sup_3 = x.SUPLENTE_3_LOL
                    }).FirstOrDefault();
                }

                model.InscricoesOpen = torneio.INSCRICOES;
                model.OnlySubs = torneio.ONLY_SUBS;
                model.CupName = torneio.NAME;
            }

            return View(model);
        }

        string ToRoman(int num)
        {
            string[] numerais = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };
            int[] valores = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };

            string resultado = "";

            for (int i = 0; i < valores.Length; i++)
            {
                while (num >= valores[i])
                {
                    resultado += numerais[i];
                    num -= valores[i];
                }
            }

            return resultado;
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public async Task<IActionResult> TurnInscricoes(bool turn)
        {
            Torneios activeCup = _db.Torneios.FirstOrDefault(x => x.ACTIVE);

            try
            {
                activeCup.INSCRICOES = turn;

                _db.SaveChanges();

                string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                string action = "";

                if(turn)
                {
                    action = "O user " + userName + " ativou as inscrições.";
                }
                else
                {
                    action = "O user " + userName + " desativou as inscrições.";
                }

                RegisterLogs(action);
            }
            catch(Exception ex)
            {

            }

            return Ok();
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public async Task<IActionResult> TurnOnlySubs(bool turn)
        {
            Torneios activeCup = _db.Torneios.FirstOrDefault(x => x.ACTIVE);

            try
            {
                activeCup.ONLY_SUBS = turn;

                _db.SaveChanges();

                string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                string action = "";

                if (turn)
                {
                    action = "O user " + userName + " ativou as inscrições só para subs.";
                }
                else
                {
                    action = "O user " + userName + " desativou as inscrições só para subs.";
                }

                RegisterLogs(action);
            }
            catch (Exception ex)
            {

            }

            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public IActionResult RemoveTorneio()
        {
            Torneios torneio = _db.Torneios.FirstOrDefault(x => x.ACTIVE);

            if(torneio == null)
            {
                TempData["Error"] = "true";
                TempData["Message"] = "Não existem torneios ativos.";

                return RedirectToAction("Dashboard", "Home");
            }

            if (torneio.WINNER == null)
            {
                TempData["Error"] = "true";
                TempData["Message"] = "Não existe uma equipa vencedora do torneio.";

                return RedirectToAction("Dashboard", "Home");
            }

            if (torneio.MVP == null)
            {
                TempData["Error"] = "true";
                TempData["Message"] = "É necessário escolher o MVP.";

                return RedirectToAction("Dashboard", "Home");
            }

            try
            {
                torneio.END_DATE = DateTime.Now;
                torneio.ACTIVE = false;

                _db.SaveChanges();

                string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                string action = "O user " + userName + " terminou o torneio: " + torneio.NAME;

                RegisterLogs(action);

                TempData["Error"] = "false";
                TempData["Message"] = "Torneio terminado com sucesso!";
            }
            catch(Exception ex)
            {
                TempData["Error"] = "true";
                TempData["Message"] = "Ocorreu um erro.";
            }

            return RedirectToAction("Dashboard", "Home");
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public async Task<IActionResult> SaveMVP(int id)
        {
            Torneios activeCup = _db.Torneios.FirstOrDefault(x => x.ACTIVE);

            try
            {
                activeCup.MVP = id;

                _db.SaveChanges();
            }
            catch (Exception ex)
            {

            }

            return Ok();
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public async Task<JsonResult> TournmentName(string name)
        {
            Torneios activeCup = _db.Torneios.FirstOrDefault(x => x.ACTIVE);
            string status = "Ok";

            try
            {
                activeCup.NAME = name;

                _db.SaveChanges();

                string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                string action = "O user " + userName + " alterou o nome do torneio para: " + name;

                RegisterLogs(action);
            }
            catch (Exception ex)
            {
                status = "Nok";
            }

            return Json(new { status = status });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public IActionResult AddTournment()
        {
            int cupID = _db.Torneios.Any() ? _db.Torneios.Max(x => x.ID) + 1 : 1;

            string roman = ToRoman(cupID);

            TempData["Error"] = "false";
            TempData["Message"] = "Torneio adicionado com sucesso!";

            try
            {
                Torneios newTournment = new Torneios()
                {
                    ID = cupID,
                    NAME = "Torneio dos Gladiadores " + roman,
                    START_DATE = DateTime.Now,
                    ACTIVE = true,
                    INSCRICOES = false,
                    ONLY_SUBS = false
                };

                _db.Torneios.Add(newTournment);
                _db.SaveChanges();

                string userName = User.FindFirst(ClaimTypes.Name)?.Value;
                string action = "O user " + userName + " criou um novo torneio!";

                RegisterLogs(action);
            }
            catch(Exception ex)
            {
                TempData["Error"] = "true";
                TempData["Message"] = "Ocorreu um erro ao adicionar o torneio.";
            }

            return RedirectToAction("Dashboard", "Home");
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public void RegisterLogs(string action) 
        {
            Logs newLog = new Logs()
            {
                ACTION = action,
                DATE = DateTime.Now
            };

            _db.Logs.Add(newLog);
            _db.SaveChanges();
        }
    }
}