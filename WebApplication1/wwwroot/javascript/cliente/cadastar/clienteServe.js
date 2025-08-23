var clienteServe = (function () {
    'use strict';


    function cadastrar(view, callback) {
        $.ajax({
            type: "POST",
            url: "Cliente/Cadastrar",
            //processData: false,
            data: JSON.stringify(view),
            processData: false,
            contentType: 'application/json',
            success: function (result) {
                callback(result);
            },
            error: function (result) {
                console.log(result);
            }
        })
    }

    function editar(id, callback) {
        $.ajax({
            type: "GET",
            url: "Cliente/GetById",
            //processData: false,
            data: { "id": id },
            processData: false,
            contentType: 'application/json',
            success: function (result) {
                callback(result);
            },
            error: function (result) {
                console.log(result);
            }
        })
    }

    function obterTodos(callback) {
        $.ajax({
            type: "GET",
            url: "Cliente/GetAsync",
            processData: false,
            processData: false,
            contentType: 'application/json',
            success: function (result) {
                callback(result);
            },
            error: function (result) {
                console.log(result);
            }
        })
    }

    function deletar(id, callback) {
        $.ajax({
            type: "GET",
            url: "Cliente/Deletar",
            processData: false,
            data: { "id": id },
            processData: false,
            contentType: 'application/json',
            success: function (result) {
                callback(result);
            },
            error: function (result) {
                console.log(result);
            }
        })
    }

    function gridCliente(grid) {

        $(grid).DataTable({
            "processing": true,
            "serverSide": true,
            ajax: {
                url: 'Cliente/Grid',
                method: 'get',
                "contentType": "application/json charset=utf-8",
                dataSrc: function (response) {
                    return response.data;
                }
            },
            "language": {
                "processing": "processing..."
            },
            columns: [
                { data: 'nome' },
                { data: 'endereco' },
                { data: 'email' },
                { data: 'cpf' }
            ],
            error: function (xhr, error, code) {
                console.log("Error " + code);
            }
        });



    }

    function pesquisaComplete(pesquisa) {
        $.ajax({
            type: "GET",
            url: "Cliente/ObterProdutos",
            processData: false,
            data: { "id": pesquisa },
            processData: false,
            contentType: 'application/json',
            success: function (result) {
                callback(result);
            },
            error: function (result) {
                console.log(result);
            }
        })
    }


  

    return {
        cadastrar: cadastrar,
        editar: editar,
        deletar: deletar,
        obterTodos: obterTodos,
        gridCliente: gridCliente
    };

})();
