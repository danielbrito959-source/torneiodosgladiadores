var listaIDs = [];

$(document).ready(function () {

    var tops = $(".top-role");

    tops.each(function (index, element)
    {
        var id = $(element).val();
        
        if (id != undefined)
        {
            listaIDs.push(id);
        }
    });

    var jungles = $(".jungler-role");

    jungles.each(function (index, element)
    {
        var id = $(element).val();

        if (id != undefined)
        {
            listaIDs.push(id);
        }
    });

    var mids = $(".mid-role");

    mids.each(function (index, element)
    {
        var id = $(element).val();

        if (id != undefined)
        {
            listaIDs.push(id);
        }
    });

    var adcs = $(".adc-role");

    adcs.each(function (index, element)
    {
        var id = $(element).val();

        if (id != undefined)
        {
            listaIDs.push(id);
        }
    });

    var supports = $(".support-role");

    supports.each(function (index, element)
    {
        var id = $(element).val();

        if (id != undefined)
        {
            listaIDs.push(id);
        }
    });

    var suplente1s = $(".suplente1-role");

    suplente1s.each(function (index, element)
    {
        var id = $(element).val();

        if (id != undefined)
        {
            listaIDs.push(id);
        }
    });

    var suplente2s = $(".suplente2-role");

    suplente2s.each(function (index, element)
    {
        var id = $(element).val();

        if (id != undefined)
        {
            listaIDs.push(id);
        }
    });

    var suplente3s = $(".suplente3-role");

    suplente3s.each(function (index, element)
    {
        var id = $(element).val();

        if (id != undefined)
        {
            listaIDs.push(id);
        }
    });

    $(".select-form").on("click", function () {

        var select = $(this).data("select");

        $(this).closest(".div-label-form").find(".options-form.options-" + select).toggleClass("d-none");
    });

    $(".option-rank").on("click", function () {

        var _this = $(this);
        var isSuplente = $(this).hasClass("rank-suplente");
        var rank = $(this).text().trim();

        if (!isSuplente)
        {
            var role = $(this).data("role");
        }
        else
        {
            var role = $(this).closest(".col-role").find(".select-form.select-role").text();
        }

        var team = $(this).data("team");

        $(this).closest(".div-label-form").find(".select-form.select-rank").text(rank);
        $(this).closest(".options-form.options-rank").addClass("d-none");

        $.ajax({
            url: "/Home/GetInscricoes",
            type: "GET",
            data: {
                role: role,
                rank: rank,
                team: team,
                listaIDs: listaIDs
            },
            traditional: true,
            success: function (response)
            {
                if (isSuplente)
                {
                    _this.closest(".col-role").find(".options-lol").empty();
                }
                else
                {
                    $(".options-" + role + "-" + team).empty();
                }

                if (response.lol != undefined)
                {
                    if (isSuplente)
                    {
                        _this.closest(".col-role").find(".options-lol").append(response.lol);
                    }
                    else
                    {
                        $(".options-" + role + "-" + team).append(response.lol);
                    }
                }
                else
                {
                    if (isSuplente)
                    {
                        _this.closest(".col-role").find(".options-lol").append("<a class='option-form'>Sem jogadores.</a>");
                    }
                    else
                    {
                        $(".options-" + role + "-" + team).append("<a class='option-form'>Sem jogadores.</a>");
                    }
                }
            },
            error: function ()
            {
                toastr.error("Ocorreu um erro.");
            }
        })
    });

    $(".option-role").on("click", function () {

        var _this = $(this);

        var role = $(this).text().trim();
        var rank = $(this).closest(".col-role").find(".select-rank").text().trim();
        var team = $(this).data("team");

        $(this).closest(".position-relative").find(".select-role").text(role);
        $(this).closest(".col-role").find(".set-role").val(role);

        $(this).closest(".options-role").addClass("d-none");

        $.ajax({
            url: "/Home/GetInscricoes",
            type: "GET",
            data: {
                role: role,
                rank: rank,
                team: team,
                listaIDs: listaIDs
            },
            traditional: true,
            success: function (response)
            {
                _this.closest(".col-role").find(".options-lol").empty();

                if (response.lol != undefined)
                {
                    _this.closest(".col-role").find(".options-lol").append(response.lol);
                }
                else
                {
                    _this.closest(".col-role").find(".options-lol").append("<a class='option-form'>Sem jogadores.</a>");
                }
            },
            error: function () {
                toastr.error("Ocorreu um erro.");
            }
        })
    });

    $(".select-lol").on("click", function () {
        
        var _this = $(this);

        var isOpen = $(this).closest(".div-label-form").find(".options-lol").hasClass("d-none");
        var isSuplente = $(this).hasClass("suplente-lol");

        if (!isOpen)
        {
            var rank = $(this).closest(".col-role").find(".select-rank").text().trim();

            if (!isSuplente)
            {
                var role = $(this).data("role");
            }
            else
            {
                var role = $(this).closest(".col-role").find(".select-role").text().trim();
            }
            
            var team = $(this).data("team");
            
            $.ajax({
                url: "/Home/GetInscricoes",
                type: "GET",
                data: {
                    role: role,
                    rank: rank,
                    team: team,
                    listaIDs: listaIDs
                },
                traditional: true,
                success: function (response)
                {
                    $(".options-" + role + "-" + team).empty();
                    $(".options-fill-" + team).empty();

                    if (response.lol != undefined)
                    {
                        if (!isSuplente)
                        {
                            _this.closest(".div-label-form").find(".options-lol").append(response.lol);
                        }
                        else
                        {
                            _this.closest(".div-label-form").find(".options-fill-" + team).append(response.lol);
                        }                        
                    }
                    else
                    {
                        if (!isSuplente)
                        {
                            _this.closest(".div-label-form").find(".options-lol").append("<a class='option-form'>Sem jogadores.</a>");
                        }
                        else
                        {
                            _this.closest(".div-label-form").find(".options-fill-" + team).append("<a class='option-form'>Sem jogadores.</a>");
                        }
                    }
                },
                error: function ()
                {
                    toastr.error("Ocorreu um erro.");
                }
            })
        }
    });

    $(".remover-role").on("click", function () {

        $(this).closest(".col-role").find(".select-rank").text("Rank*");
        $(this).closest(".col-role").find(".select-lol").text("Nick do LoL*");
        $(this).closest(".col-role").find(".input-form").val(null);
        $(this).closest(".col-role").find(".options-lol").addClass("d-none");
        $(".options-lol").empty();
        $(this).closest(".col-role").find(".options-rank").addClass("d-none");
        $(this).closest(".col-role").find(".title-role input").val(null);
        $(this).closest(".col-role").find(".set-role").val(null);
        $(this).closest(".col-role").find(".select-role").text("Role*");

        var id = $(this).data("remove");
        
        listaIDs = listaIDs.filter(item => item != id);
    });

    $("#teamsForm").validate({
        ignore: [],
        rules: {},
        messages: {},
        submitHandler: function (form)
        {
            form.submit();
        }
    });

    $.each($('.top-role'), function () {
        $(this).rules("add", {
            required: true,
            messages: {
                required: "Falta preencher este top laner."
            }
        });
    });

    $.each($('.jungler-role'), function () {
        $(this).rules("add", {
            required: true,
            messages: {
                required: "Falta preencher este jungler."
            }
        });
    });

    $.each($('.mid-role'), function () {
        $(this).rules("add", {
            required: true,
            messages: {
                required: "Falta preencher este mid laner."
            }
        });
    });

    $.each($('.adc-role'), function () {
        $(this).rules("add", {
            required: true,
            messages: {
                required: "Falta preencher este adc."
            }
        });
    });

    $.each($('.support-role'), function () {
        $(this).rules("add", {
            required: true,
            messages: {
                required: "Falta preencher este support."
            }
        });
    });
});

$(document).on("click", ".option-lol", function () {

    var _this = $(this);

    var id = $(this).data("lol");
    var role = $(this).data("role");
    var team = $(this).data("team");
    var nome = $(this).text().trim();
    
    var oldId = $(this).closest(".col-role").find(".remover-role").attr("data-remove");
    
    if (oldId != undefined && oldId != "")
    {
        listaIDs = listaIDs.filter(item => item != oldId);
    }

    $(this).closest(".col-role").find(".remover-role").attr("data-remove", id);
    $(this).closest(".col-role").find(".title-role input").val(id);

    if (nome != undefined)
    {
        $(this).closest(".div-label-form").find(".select-form").text(nome);
    }

    $.ajax({
        url: "/Home/GetNicknames?id=" + id,
        type: "GET",
        success: function (response)
        {
            listaIDs.push(id);

            if (response.twitch != undefined)
            {
                _this.closest(".col-role").find(".twitch-input").val(response.twitch);
            }

            if (response.discord != undefined)
            {
                _this.closest(".col-role").find(".discord-input").val(response.discord);
            }

            $(".options-form.options-lol").addClass("d-none");
        },
        error: function ()
        {
            toastr.error("Ocorreu um erro.");
        }
    })
});