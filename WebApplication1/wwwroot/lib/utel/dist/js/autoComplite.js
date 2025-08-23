var complete = (function (id, url) {
    'use strict';

    $(id).select2({
        placeholder: 'Selecione..',
        theme: 'bootstrap-5',
        ajax: {
            url: url,
            dataType: 'json',
            delay: 250,
            processResults: function (data) {
                return {
                    results: $.map(data, function (item) {
                        return {
                            text: item.key,
                            id: item.valor,
                        }
                    })
                };
            },
            cache: true
        },
        minimumInputLength: 1,
        success: function (response) {

            console.log(response);
        }
    });

});