
var MensagemToastr = (function (tipo, mensagem) {

    'use strict';

    toastr.options = {
        "closeButton": false,
        "debug": false,
        "newestOnTop": false,
        "progressBar": false,
        "positionClass": "toast-top-right",
        "preventDuplicates": false,
        "onclick": null,
        "showDuration": "300",
        "hideDuration": "1000",
        "timeOut": "5000",
        "extendedTimeOut": "1000",
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut"
    };

    switch (tipo) {
        case "success":
            return toastr.success(mensagem);
            break;
        case "info":
            return toastr.info(mensagem);
            break;
        case "warning":
            return toastr.warning(mensagem);
            break;
        case "error":
            return toastr.error(mensagem);
            break;

        default:
            return toastr.success(mensagem);
    };


});



