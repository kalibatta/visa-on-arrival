function showConfirm() {
    msgBoxImagePath = 'img/';
    var isOk = false;
    $.msgBox({
        title: "U-Collection",
        content: "Proceed to complete this action?",
        type: "confirm",
        buttons: [{ value: "Yes" }, { value: "No"}],
        success: function (result) {
            if (result == "Yes") {
                isOk = true;
            }
        },
        afterClose: function () { return isOk; },
        opacity: 0.7
    });
    return isOk;
}

function showUploadSummary() {
    $("#updateSummaryDialog").dialog({
        maxWidth:600,
        maxHeight: 400,
        width: 600,
        height: 400,
        autoOpen: false,
        moDataAccessLayer: true,
        bgiframe: true,
        buttons: {Close: function() {$( this ).dialog( "close" );}}
    });
    $('#updateSummaryDialog').dialog('open');
}

function showProgressDialog() {
    $("#progressDialog").dialog({
        autoOpen: false,
        moDataAccessLayer: true,
        bgiframe: true,
    });
    $('#progressDialog').dialog('open');
}

function hideProgressDialog() {
    if ($('#progressDialog').dialog('isOpen')) {
        $('#progressDialog').dialog('close');
    }
}

$(document).ready(function () {

    Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(showProgressDialog);
    //Sys.WebForms.PageRequestManager.getInstance().add_endRequest(hideProgressDialog);
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
       if (args.get_error() && args.get_error().name ==='Sys.WebForms.PageRequestManagerTimeoutException') 
       {
           alert('Timeout expired!');
           // remember to set errorHandled = true to keep from getting a popup from the AJAX library itself 
           args.set_errorHandled(true);
       }
       else{
           if ($('#progressDialog').dialog('isOpen')) {
                $('#progressDialog').dialog('close');
            } 
       }
   });
});

