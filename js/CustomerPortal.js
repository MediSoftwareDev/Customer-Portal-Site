
$(document).ready(function () {
    $(".datebox").datepicker({
        showOn: "both",
        buttonImage: rootUrl + "images/calendar.png",
        buttonImageOnly: true
    });
})

function ChangeMenuOn(a) {
    var a;
    //alert(a);
    var anc = document.getElementById(a);

    if (anc.id == "lbContactForm") {
        anc.style.color = "#FFFFFF";
    }
    else {
      
        anc.style.color = "#99CC00";
    }

    anc.style.border = "1px solid lightgray";
    anc.style.borderRadius = "25px";
    anc.style.borderSpacing = "10px"
    anc.style.padding = "8px";
    anc.style.textAlign = "center";
}

function ChangeMenuOff(a) {
    var a;
    //alert(a);
    var anc = document.getElementById(a);

    anc.style.color = "#000000";
    anc.style.border = "none";
    anc.style.textAlign = "center";
}

function ChangeSubMenuOn(a) {
    var a;
    //alert(a);
    var anc = document.getElementById(a);

    anc.style.color = "#99CC00";
}

function ChangeSubMenuOff(a) {
    var a;
    //alert(a);
    var anc = document.getElementById(a);

    anc.style.color = "#000000";
}


function ChangePageLinkOn(a) {
    var a;
    var anc = document.getElementById(a);

    anc.style.color = "#99CC00";
}

function ChangePageLinkOff(a) {
    var a;
    var anc = document.getElementById(a);

    anc.style.color = "Blue";
}


