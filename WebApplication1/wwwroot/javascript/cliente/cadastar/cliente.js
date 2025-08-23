
//import toastrmensagem from '../utel/toastrmensagem.js';

var clientes = (function () {


    let scope = {

        campo: {
            id: $("#id"),
            nome: $("#nome"),
            endereco: $("#endereco"),
            email: $("#email"),
            nomeProduto: $("#nomeProduto"),
            pesquisaProduto: $("#pesquisaProduto"),
            valorProduto: $("#valorProduto"),
            tipoProduto: $("#tipoProduto"),
            qtdProduto: $("#qtdProduto"),
            ckbPesquisa: $("#ckbPesquisa"),
            mostrarPesquisa: $(".mostrarPesquisa"),
        },
        botao: {
            salvar: $("#btnSalvar"),
            pesquisar: $("#btnPesquisar")
        },
        grid: $("#gridCliente"),

        form: $("#formCliente")


    };



    scope.botao.salvar.on('click', function (e) {

        if (scope.form.valid()) {

        }
        clienteServe.cadastrar(preencherCampos(),
            callback = function (result) {
                MensagemToastr('success', result.mensagem);
            }

        );

        
    });

    // console.log(scope.campo);
    // alert(e);

  

    let preencherCampos = function () {
        let view = {
            nome: scope.campo.nome.val(),
            endereco: scope.campo.endereco.val(),
            email: scope.campo.email.val(),
            cpf: scope.campo.cpf.val(),
        };

        return view;


    }

    let comportamentoCampos = function (valor) {
        scope.campo.nomeProduto.prop("disabled", valor);
        scope.campo.valorProduto.prop("disabled", valor);
        scope.campo.tipoProduto.prop("disabled", valor);
        scope.campo.qtdProduto.prop("disabled", valor);
    }


    


    scope.campo.ckbPesquisa.on("click", function (e) {
        if ($(this).is(":checked"))
            scope.campo.mostrarPesquisa.removeClass("d-none");
        else
            scope.campo.mostrarPesquisa.addClass("d-none");
    });
   




    $(document).ready(function () {

        comportamentoCampos(true);

        clienteValidation(scope.form);
        
        complete(scope.campo.pesquisaProduto, "Cliente/ObterProdutos");

        clienteServe.gridCliente(scope.grid);

    });


})();





