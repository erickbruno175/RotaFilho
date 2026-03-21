document.addEventListener("DOMContentLoaded", function () {

    $(document).on("click", ".btn-deletar", function () {

        console.log("clicou deletar"); // 🔥 teste

        var id = $(this).data("id");

        if (!confirm("Tem certeza que deseja deletar este filho?"))
            return;

        $.ajax({
            url: "/filho/delete-filho/" + id, // ⚠️ CONFERE ISSO
            type: "POST",
            success: function (response) {

                if (response.erro) {
                    alert(response.mensagem);
                } else {
                    alert(response.mensagem);

                    $("#linha-" + id).fadeOut(300, function () {
                        $(this).remove();
                    });
                }
            },
            error: function () {
                alert("Erro ao deletar.");
            }
        });

    });
});