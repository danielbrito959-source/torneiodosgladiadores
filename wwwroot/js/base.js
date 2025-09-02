$(document).ready(function () {

    var error = $("#Error").val();
    var message = $("#Message").val();

    if (error == "true")
    {
        toastr.error(message);
    }

    if (error == "false")
    {
        toastr.success(message);
    }

    $(".twitch-geral").on("click", function () {

        window.location.href = "/Account/TwitchLogin";
    });
});