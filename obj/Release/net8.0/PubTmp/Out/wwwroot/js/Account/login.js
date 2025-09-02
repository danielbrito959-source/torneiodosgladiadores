$(document).ready(function () {

    $(".login-twitch").on("click", function () {
        
        window.location.href = "/Account/TwitchLogin?isMod=" + true;
    });
});