$(document).ready(function () {

    $(".select-form").on("click", function () {

        var select = $(this).data("select");

        $(".options-form.options-" + select).toggleClass("d-none");
    });

    $(".option-form").on("click", function () {

        var option = $(this).text().trim();
        var input = $(this).data("input");

        $(".select-form.select-" + input.toLowerCase()).text(option);
        $("#" + input).val(option);
        $("#" + input).valid();

        $(".options-form.options-" + input.toLowerCase()).addClass("d-none");
    });

    $(".option-form").on("keydown", function (event) {

        var value = $(this).val();

        if (value.length == 5)
        {
            event.preventDefault();
        }
    });

    $("#inscricoesForm").validate({
        ignore: [],
        rules: {
            RANK: { required: true },
            MAIN_LANE: { required: true },
            SEC_LANE: { required: true },
            TWITCH: { required: true },
            LOL: { required: true },
            TAG: { required: true },
            DISCORD: { required: true }
        },
        messages: {
            RANK: "Campo obrigatório.",
            MAIN_LANE: "Campo obrigatório.",
            SEC_LANE: "Campo obrigatório.",
            TWITCH: "Campo obrigatório.",
            LOL: "Campo obrigatório.",
            TAG: "Campo obrigatório.",
            DISCORD: "Campo obrigatório."
        },
        submitHandler: function (form) {
            form.submit();
        }
    });
});