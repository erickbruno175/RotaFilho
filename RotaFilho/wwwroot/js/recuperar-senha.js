document.addEventListener("DOMContentLoaded", function () {

    $("#formRecuperar").submit(function (e) {

        e.preventDefault();

        var email = $("#emailRecuperar").val();

        if (!email) {
            $("#msgRecuperar").html("<span class='text-danger'>Digite um e-mail válido.</span>");
            return;
        }

        $.ajax({
            url: "/acesso/recuperar-senha",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({
                email: email
            }),
            beforeSend: function () {
                $("#msgRecuperar").html("Enviando...");
            },
            success: function (response) {

                if (response.sucesso) {
                    $("#msgRecuperar").html("<span class='text-success'>" + response.mensagem + "</span>");
                    $("#formRecuperar")[0].reset();
                } else {
                    $("#msgRecuperar").html("<span class='text-danger'>" + response.mensagem + "</span>");
                }
            },
            error: function () {
                $("#msgRecuperar").html("<span class='text-danger'>Erro ao enviar solicitação.</span>");
            }
        });

    });

});