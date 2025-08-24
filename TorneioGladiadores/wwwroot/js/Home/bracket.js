$(document).ready(function ()
{

});

$(document).on("click", ".select-team", function ()
{
    var _this = $(this);
    var bracket = $(this).data("bracket");
    var round = $(this).data("round");
    var game = $(this).data("game");
    var cup = $(this).data("cup");
    var position = $(this).data("position");
    var nextgame = $(this).data("nextgame");

    $(this).toggleClass("open");

    if ($(this).hasClass("open"))
    {
        $.ajax({
            url: "/Home/GetTeams?bracket=" + bracket + "&round=" + round + "&game=" + game + "&cup=" + cup + "&position=" + position + "&nextgame=" + nextgame,
            type: "GET",
            success: function (response)
            {
                if (response.teamsList != undefined)
                {
                    _this.append(response.teamsList);
                }
            },
            error: function ()
            {
                toastr.error("Ocorreu um erro.");
            }
        })
    }
    else
    {
        $(this).find('.append-team').remove();
    }
});

$(document).on("click", ".add-team-bracket", function () {
    
    var id = $(this).data("team");
    var bracket = $(this).data("bracket");
    var game = $(this).data("game");
    var round = $(this).data("round");
    var position = $(this).data("position");
    var nextgame = $(this).data("nextgame");
    var lastround = $(this).data("lastround");
    var losergame = $(this).data("losergame");

    var team = $(this).text().trim();
    $(this).closest(".select-team").text(team);

    $.ajax({
        url: "/Home/SaveBracket",
        type: "POST",
        data:
        {
            team: id,
            bracket: bracket,
            game: game,
            round: round,
            position: position,
            nextgame: nextgame,
            lastround: lastround,
            losergame: losergame
        },
        success: function (response)
        {
            if (response.status == "Ok")
            {
                if (response.bracket == "Final")
                {
                    $(".final-column-" + response.round + " .final-game-" + response.game + ".final-pos-" + response.position).text(response.tag);
                    $(".final-column-" + response.round + " .final-game-" + response.game + ".final-pos-" + response.position).attr("data-team", response.id);
                }
                else
                {
                    $(".loser-column-" + response.round + " .loser-game-" + response.game + ".loser-pos-" + response.position).text(response.tag);
                    $(".loser-column-" + response.round + " .loser-game-" + response.game + ".loser-pos-" + response.position).attr("data-team", response.id);
                }
            }
        },
        error: function ()
        {

        }
    })
});