//import toastrmensagem from '../utel/toastrmensagem.js';
var clientes = (function() {


    let scope = {
        campo: {
            id: $("#id"),
            nome: $("#nome"),
            endereco: $("#endereco"),
            email: $("#email"),
            cpf: $("#cpf"),
        },
        botao: {
            salvar: $("#btnSalvar")
        },
        form: $("#formCliente")
    };


    scope.botao.salvar.on('click', function(e) {

        if (scope.form.valid()) {
        }
        clienteServe.cadastrar(preencherCampos(),
            callback = function(result) {
                MensagemToastr('success', result.mensagem);
            }

        );


    });

    // console.log(scope.campo);
    // alert(e);
    let preencherCampos = function() {
        let view = {
            nome: scope.campo.nome.val(),
            endereco: scope.campo.endereco.val(),
            email: scope.campo.email.val(),
            cpf: scope.campo.cpf.val(),
        };

        return view;


    };


    $(document).ready(function() {

        clienteValidation(scope.form);

    });


})();
