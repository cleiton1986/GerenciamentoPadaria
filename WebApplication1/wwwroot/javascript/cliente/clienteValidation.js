
var clienteValidation = function (form) {

    jQuery.validator.addMethod("cpfValidacao", function (value, element) {
        return this.optional(element) || /^([0-9]{3}\.?[0-9]{3}\.?[0-9]{3}\-?[0-9]{2}|[0-9]{2}\.?[0-9]{3}\.?[0-9]{3}\/?[0-9]{4}\-?[0-9]{2})$/.test(value);
    }, "Formato: 00.000.000-00");


   $(form).validate({
       debug: true,
       errorClass: "my-error-class",
       validClass: "my-valid-class",
       highlight: function (element) {
           $(element).parent().parent().addClass('has-error');
       },
       unhighlight: function (element) {
           $(element).parent().parent().removeClass('has-error');
       },
       focusCleanup: false,
       errorLabelContainer: "input .labell",
       errorElement: "div",
       rules: {
            nome: {
                required: true,
                maxlength: 100,
                minlength: true
            },
            cpf: {
                required: true,
                cpfValidacao: true,
                maxlength: 11
            },
            email: {
                required: true,
                email: true
            },
            endereco: {
                required: true,
                maxlength: 100
            }
        },
        messages: {
            nome: {
                required: "Nome é obrigatório.",
                maxlength: "O nome deve no máximo 100 caracteres",
                minlength: "O nome deve ter pelo menos 3 caracteres"
            },
            cpf: {
                required: "Cpf é obrigatório.",
                maxlength: "Cpf deve no máximo 11 caracteres"
            },
            email: {
                required: "E-mail é obrigatório.",
                email: "E-mail inválido"
            },
            endereco: {
                required: "Endereço é obrigatório.",
                maxlength: "O Endereço deve no máximo 100 caracteres",
                minlength: "O Endereço deve ter pelo menos 3 caracteres"
            },
        }
    });

}

