$(document).ready(function () {

    // Animación 1
    $("#btnAnimacion").click(function () {
        $("#infoExtra").slideToggle();
    });

    // Animación 2
    $(".img-galeria").hover(
        function () {
            $(this).fadeTo(200, 0.5);
        },
        function () {
            $(this).fadeTo(200, 1);
        }
    );

});