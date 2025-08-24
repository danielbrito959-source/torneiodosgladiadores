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
            HomeModel model = new HomeModel();

            var twitchId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var displayName = User.FindFirst(ClaimTypes.Name)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            var accessToken = await HttpContext.GetTokenAsync("access_token");

            try
            {
                TwitchLogin newLogin = new TwitchLogin() 
                {
                    TWITCH_ID = SimpleAesEncryption.Encrypt(twitchId),
                    NAME = displayName,
                    EMAIL = SimpleAesEncryption.Encrypt(email),
                    LOGIN = DateTime.Now,
                    LOGOUT = null
                };

                if (!string.IsNullOrEmpty(displayName) && displayName == "KamusLoL")
                {
                    var refreshToken = await HttpContext.GetTokenAsync("refresh_token");

                    Permissions streamer = _db.Permissions.FirstOrDefault(x => x.USERNAME == displayName);

                    if(streamer != null)
                    {
                        if (string.IsNullOrEmpty(streamer.TWITCH_ID) || (streamer.TWITCH_ID != SimpleAesEncryption.Encrypt(twitchId)))
                        {
                            streamer.TWITCH_ID = SimpleAesEncryption.Encrypt(twitchId);
                        }

                        if (string.IsNullOrEmpty(streamer.TOKEN) || (streamer.TOKEN != SimpleAesEncryption.Encrypt(accessToken)))
                        {
                            streamer.TOKEN = SimpleAesEncryption.Encrypt(accessToken);
                        }

                        if (string.IsNullOrEmpty(streamer.RENEW_TOKEN) || (streamer.RENEW_TOKEN != SimpleAesEncryption.Encrypt(refreshToken)))
                        {
                            streamer.RENEW_TOKEN = SimpleAesEncryption.Encrypt(refreshToken);
                        }
                    }
                }
                else
                {
                    var streamer = _db.Permissions.FirstOrDefault(x => x.USERNAME.ToLower() == "kamuslol");

                    if (streamer != null)
                    {
                        if(!string.IsNullOrEmpty(streamer.TWITCH_ID) && !string.IsNullOrEmpty(streamer.TOKEN))
                        {
                            var broadcasterId = SimpleAesEncryption.Decrypt(streamer.TWITCH_ID);
                            var streamerToken = SimpleAesEncryption.Decrypt(streamer.TOKEN);

                            var scopes = await GetTokenScopes(streamerToken);

                            if (scopes.Length == 0)
                            {
                                var decryptedRefresh = SimpleAesEncryption.Decrypt(streamer.RENEW_TOKEN);
                                var (newToken, newRefresh) = await RefreshAccessTokenAsync(decryptedRefresh);

                                if (!string.IsNullOrEmpty(newToken))
                                {
                                    streamer.TOKEN = SimpleAesEncryption.Encrypt(newToken);
                                    streamer.RENEW_TOKEN = SimpleAesEncryption.Encrypt(newRefresh);
                                    _db.SaveChanges();

                                    streamerToken = newToken;

                                    scopes = await GetTokenScopes(streamerToken);
                                }
                            }

                            if (scopes.Contains("channel:read:subscriptions"))
                            {
                                bool isSub = await IsViewerSubscriber(twitchId, broadcasterId, streamerToken);
                                newLogin.IS_SUB = isSub;
                            }
                            else
                            {
                                newLogin.IS_SUB = false;
                            }
                        }
                    }
                }

                _db.TwitchLogin.Add(newLogin);
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "true";
                TempData["Message"] = "Ocorreu um erro.";
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, twitchId),
                new Claim(ClaimTypes.Name, displayName),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, _db.Permissions.Any(x => x.USERNAME == displayName) ? _db.Permissions.FirstOrDefault(x => x.USERNAME == displayName).ROLE : "User"),
                new Claim("IsLogin", "true")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            model.SideBar = _db.Permissions.Any(x => x.TWITCH_ID == SimpleAesEncryption.Encrypt(twitchId));

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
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

        [HttpGet]
        public async Task<bool> IsViewerSubscriber(string viewerId, string broadcasterId, string streamerAccessToken)
        {
            using var client = new HttpClient();

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", streamerAccessToken);
            client.DefaultRequestHeaders.Add("Client-Id", _config["TwitchID:ClientId"]);

            var url = $"https://api.twitch.tv/helix/subscriptions/user?broadcaster_id={broadcasterId}&user_id={viewerId}";
            var response = await client.GetAsync(url);

            //if (!response.IsSuccessStatusCode)
            //{
            //    return false;
            //}

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonDocument.Parse(json);

            return data.RootElement.GetProperty("data").GetArrayLength() > 0;
        }

        public async Task<string[]> GetTokenScopes(string accessToken)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("OAuth", accessToken);

            var response = await client.GetAsync("https://id.twitch.tv/oauth2/validate");
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return Array.Empty<string>();

            var json = JsonDocument.Parse(content);
            var scopes = json.RootElement.GetProperty("scopes")
                .EnumerateArray()
                .Select(x => x.GetString())
                .ToArray();

            return scopes;
        }

        public async Task<(string accessToken, string refreshToken)> RefreshAccessTokenAsync(string refreshToken)
        {
            using var client = new HttpClient();

            var parameters = new Dictionary<string, string>
            {
                { "grant_type", "refresh_token" },
                { "refresh_token", refreshToken },
                { "client_id", _config["TwitchID:ClientId"] },
                { "client_secret", _config["TwitchID:ClientSecret"] }
            };

            var content = new FormUrlEncodedContent(parameters);

            var response = await client.PostAsync("https://id.twitch.tv/oauth2/token", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Erro ao renovar token: " + responseBody);
                return (null, null);
            }

            var json = JsonDocument.Parse(responseBody);
            var accessToken = json.RootElement.GetProperty("access_token").GetString();
            var newRefreshToken = json.RootElement.GetProperty("refresh_token").GetString();

            return (accessToken, newRefreshToken);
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