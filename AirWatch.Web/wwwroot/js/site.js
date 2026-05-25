$.ajaxSetup({ headers: { 'X-Requested-With': 'XMLHttpRequest' } });

function showPageAlert(type, message) {
    let $alert = $('<div>')
        .addClass('alert alert-' + type + ' alert-dismissible fade show')
        .attr('role', 'alert')
        .text(message)
        .append('<button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>');
    $('#ajax-alerts').append($alert);
    setTimeout(function () { $alert.fadeOut(400, function () { $(this).remove(); }); }, 4000);
}
