using Effortless.Net.Encryption;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Buffers.Text;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Runtime.InteropServices.JavaScript;
using System.Security;
using System.Security.Claims;
using System.Text.Json;
using Torneio_dos_Gladiadores.DB;
using Torneio_dos_Gladiadores.Models;
using TorneioGladiadores.Models;
using static Torneio_dos_Gladiadores.Models.AccountModel;
using static Torneio_dos_Gladiadores.Models.HomeModel;

namespace Torneio_dos_Gladiadores.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _config;
        private readonly ILogger<AccountController> _logger;
        private readonly TorneioGladiadoresDB _db;

        public AccountController(ILogger<AccountController> logger, TorneioGladiadoresDB db, IConfiguration config)
        {
            _logger = logger;
            _db = db;
            _config = config;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult EntradaLogin()
        {
            var twitchid = Request.Cookies["Twitch"];

            bool hasPass = _db.Permissions.Any(x => x.TWITCH_ID == twitchid && !string.IsNullOrEmpty(x.PASSWORD));
            CriarCookie("HasPass", hasPass.ToString());

            return View();
        }

        public void CriarCookie(string nome, string valor, int dias = 10)
        {
            var options = new CookieOptions
            {
                Expires = DateTime.UtcNow.AddDays(dias),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax
            };

            Response.Cookies.Append(nome, valor, options);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin,Mod")]
        public async Task<IActionResult> HasPassword(AccountLogin model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "true";
                TempData["Message"] = "É necessário preencher os campos.";

                return RedirectToAction("EntradaLogin", "Account");
            }

            Permissions user = _db.Permissions.FirstOrDefault(x => x.TWITCH_ID == SimpleAesEncryption.Encrypt(model.Twitch));

            if(user == null)
            {
                TempData["Error"] = "true";
                TempData["Message"] = "Não tens permissão para entrar.";

                return RedirectToAction("Index", "Home");
            }
            else
            {
                if(string.IsNullOrEmpty(user.PASSWORD))
                {
                    if(string.IsNullOrEmpty(model.Email))
                    {
                        TempData["Error"] = "true";
                        TempData["Message"] = "É necessário preencher o email.";

                        return RedirectToAction("EntradaLogin", "Account");
                    }
                    else
                    {
                        if(!string.IsNullOrEmpty(model.Username))
                        {
                            if(_db.Permissions.Any(x => x.USERNAME == model.Username && x.EMAIL == SimpleAesEncryption.Encrypt(model.Email)))
                            {
                                var mensagem = new MailMessage();
                                mensagem.From = new MailAddress("noreply.gladiadores@gmail.com");
                                mensagem.To.Add(model.Email);
                                mensagem.Subject = "Confirmação de Acesso";
                                mensagem.Body = $@"
                                <!DOCTYPE html>
                                <html>
                                    <head>
                                        <meta charset='UTF-8' />
                                    </head>
                                    <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px;'>
                                        <div style='max-width: 600px; margin: auto; background-color: white; padding: 30px; border-radius: 10px; text-align: center; box-shadow: 0 2px 8px rgba(0,0,0,0.1);'>
                                            <img src='https://example.com/logo.png' alt='Logo' style='max-width: 150px; margin-bottom: 30px;' />
                                            <h2 style='color: #333;'>Olá, {user.USERNAME}!</h2>
                                            <p style='font-size: 16px; color: #555;'>Para conseguires entrar no Torneio dos Gladiadores com permissões é preciso criares uma password. Clicka no botão abaixo para criares a tua password!</p>
                                            <a href='https://teusite.com/continuar'
                                                style='display: inline-block; margin-top: 20px; padding: 12px 25px; background-color: #4CAF50; color: white; text-decoration: none; border-radius: 5px; font-weight: bold;'>
                                                Continuar
                                            </a>
                                        </div>
                                    </body>
                                </html>";
                                mensagem.IsBodyHtml = true;

                                using var smtp = new SmtpClient("smtp.gmail.com", 587)
                                {
                                    Credentials = new NetworkCredential("noreply.gladiadores@gmail.com", "_Xgl4d14d0r3sgm41lX_"),
                                    EnableSsl = true
                                };

                                await smtp.SendMailAsync(mensagem);

                                return RedirectToAction("EntradaLogin", "Account");
                            }
                            else
                            {
                                TempData["Error"] = "true";
                                TempData["Message"] = "Não tens permissão para entrar.";

                                return RedirectToAction("Index", "Home");
                            }
                        }
                        else
                        {
                            TempData["Error"] = "true";
                            TempData["Message"] = "Necessário preencher o User.";

                            return RedirectToAction("EntradaLogin", "Account");
                        } 
                    }
                }
                else
                {
                    if(model.Username == user.USERNAME && model.Password == SimpleAesEncryption.Decrypt(user.PASSWORD))
                    {
                        var claims = new List<Claim>
                        {
                            new Claim("Role", user.ROLE)
                        };

                        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);

                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        TempData["Error"] = "true";
                        TempData["Message"] = "User ou Password errado/a.";

                        return RedirectToAction("EntradaLogin", "Account");
                    }
                }
            }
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

        public IActionResult TwitchLogin()
        {
            return Challenge(new AuthenticationProperties
            {
                RedirectUri = Url.Action("TwitchResponse")
            }, "Twitch");
        }

        [Authorize]
        public async Task<IActionResult> TwitchResponse()
        {
            var twitchId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var displayName = User.FindFirst(ClaimTypes.Name)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var accessToken = await HttpContext.GetTokenAsync("access_token");

            bool isSub = false;

            try
            {
                var newLogin = new TwitchLogin()
                {
                    TWITCH_ID = SimpleAesEncryption.Encrypt(twitchId),
                    NAME = displayName,
                    EMAIL = SimpleAesEncryption.Encrypt(email),
                    LOGIN = DateTime.Now,
                    LOGOUT = null
                };

                if (displayName?.ToLower() == "kamuslol")
                {
                    await UpdateStreamerTokens(displayName, twitchId, accessToken);
                }
                else
                {
                    isSub = await CheckSubscription(twitchId, accessToken);
                }

                _db.TwitchLogin.Add(newLogin);
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "true";
                TempData["Message"] = "Erro no login.";
            }

            await SignInUser(twitchId, displayName, email, isSub);

            return RedirectToAction("Index", "Home");
        }

        private async Task UpdateStreamerTokens(string displayName, string twitchId, string accessToken)
        {
            var refreshToken = await HttpContext.GetTokenAsync("refresh_token");
            var streamer = _db.Permissions.FirstOrDefault(x => x.USERNAME == displayName);

            if (streamer != null)
            {
                streamer.TWITCH_ID = SimpleAesEncryption.Encrypt(twitchId);
                streamer.TOKEN = SimpleAesEncryption.Encrypt(accessToken);
                streamer.RENEW_TOKEN = SimpleAesEncryption.Encrypt(refreshToken);
            }
        }

        private async Task<bool> CheckSubscription(string twitchId, string accessToken)
        {
            try
            {
                var scopes = await GetTokenScopes(accessToken);

                if (!scopes.Contains("user:read:subscriptions") && !scopes.Contains("user_subscriptions"))
                {
                    return false;
                }

                var broadcasterId = "98914728";

                var isSub = await IsViewerSubscriber(twitchId, broadcasterId, accessToken);

                return isSub;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private async Task SignInUser(string twitchId, string displayName, string email, bool isSub)
        {
            var role = _db.Permissions.FirstOrDefault(x => x.USERNAME == displayName)?.ROLE ?? "User";

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, twitchId),
                new Claim(ClaimTypes.Name, displayName),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role),
                new Claim("IsLogin", "true"),
                new Claim("IsSub", isSub.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }

        public async Task<bool> IsViewerSubscriber(string viewerId, string broadcasterId, string accessToken)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            client.DefaultRequestHeaders.Add("Client-Id", _config["TwitchID:ClientId"]);

            var url = $"https://api.twitch.tv/helix/subscriptions/user?broadcaster_id={broadcasterId}&user_id={viewerId}";

            var response = await client.GetAsync(url);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var data = JsonDocument.Parse(json);
            var hasSubscription = data.RootElement.GetProperty("data").GetArrayLength() > 0;

            return hasSubscription;
        }

        public async Task<string[]> GetTokenScopes(string accessToken)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("OAuth", accessToken);

            var response = await client.GetAsync("https://id.twitch.tv/oauth2/validate");

            if (!response.IsSuccessStatusCode)
                return Array.Empty<string>();

            var content = await response.Content.ReadAsStringAsync();
            var json = JsonDocument.Parse(content);

            return json.RootElement.GetProperty("scopes").EnumerateArray().Select(x => x.GetString()).ToArray();
        }
    }
}