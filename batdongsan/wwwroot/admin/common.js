function SystemProcess(_id) {
    $(_id).addClass("csspinner ringed");
}
function RemoveSystemProcess(_id) {
    $(_id).removeClass("csspinner ringed");
}
function showMessage(messsage,code) {
    $.notify(messsage, code);
}