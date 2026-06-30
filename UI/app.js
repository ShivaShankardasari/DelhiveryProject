//========================================
// API URL
//========================================

const apiUrl = "https://localhost:7150/api/Shipment";

//========================================
// Global Variables
//========================================

let allShipments = [];

//========================================
// Document Ready
//========================================

$(document).ready(function () {

    loadShipments();
    loadStats();

});

//========================================
// Loading
//========================================

function showLoading() {
    $("#loading").show();
}

function hideLoading() {
    $("#loading").hide();
}

//========================================
// Notification
//========================================

function showNotification(message, success = true) {

    $("#notification")
        .stop(true, true)
        .text(message)
        .css("background", success ? "#28a745" : "#dc3545")
        .fadeIn();

    setTimeout(function () {
        $("#notification").fadeOut();
    }, 2000);

}

//========================================
// Load Shipments
//========================================

function loadShipments() {

    showLoading();

    $.ajax({

        url: apiUrl,

        type: "GET",

        success: function (data) {

            allShipments = data;

            renderTable(data);

        },

        error: function () {

            showNotification("Unable to load shipments.", false);

        },

        complete: function () {

            hideLoading();

        }

    });

}

//========================================
// Load Stats
//========================================

function loadStats() {

    $.ajax({

        url: apiUrl + "/stats",

        type: "GET",

        success: function (data) {

            $("#bookedCount").text(data.booked);
            $("#transitCount").text(data.inTransit);
            $("#ofdCount").text(data.outForDelivery);
            $("#deliveredCount").text(data.delivered);
            $("#rtoCount").text(data.rto);
            $("#totalCount").text(data.total);

        }

    });

}

//========================================
// Render Table
//========================================

function renderTable(shipments) {

    $("#shipmentBody").empty();

    $.each(shipments, function (i, s) {

        let badge = "";

        switch (s.status) {

            case "Booked":
                badge = "<span class='badge booked'>Booked</span>";
                break;

            case "In Transit":
                badge = "<span class='badge transit'>In Transit</span>";
                break;

            case "Out for Delivery":
                badge = "<span class='badge ofd'>Out for Delivery</span>";
                break;

            case "Delivered":
                badge = "<span class='badge delivered'>Delivered</span>";
                break;

            default:
                badge = "<span class='badge rto'>RTO</span>";

        }

        let row = `

<tr>

<td>${s.awbNumber}</td>

<td>${s.senderName}</td>

<td>${s.receiverName}</td>

<td>${s.origin} → ${s.destination}</td>

<td>${s.weightKg}</td>

<td>${badge}</td>

<td>

<select class="statusSelect" data-awb="${s.awbNumber}">

<option value="Booked" ${s.status=="Booked"?"selected":""}>Booked</option>

<option value="In Transit" ${s.status=="In Transit"?"selected":""}>In Transit</option>

<option value="Out for Delivery" ${s.status=="Out for Delivery"?"selected":""}>Out for Delivery</option>

<option value="Delivered" ${s.status=="Delivered"?"selected":""}>Delivered</option>

<option value="RTO" ${s.status=="RTO"?"selected":""}>RTO</option>

</select>

</td>

<td>

<button class="delete-btn" data-id="${s.shipmentId}">

Delete

</button>

</td>

</tr>

`;

        $("#shipmentBody").append(row);

    });

}  
//========================================
// Book Shipment
//========================================

$("#shipmentForm").submit(function (e) {

    e.preventDefault();

    let shipment = {
        awbNumber: $("#awb").val(),
        senderName: $("#sender").val(),
        receiverName: $("#receiver").val(),
        origin: $("#origin").val(),
        destination: $("#destination").val(),
        weightKg: parseFloat($("#weight").val()),
        status: "Booked"
    };

    showLoading();

    $.ajax({

        url: apiUrl,

        type: "POST",

        contentType: "application/json",

        data: JSON.stringify(shipment),

        success: function () {

            showNotification("Shipment Booked Successfully");

            $("#shipmentForm")[0].reset();

            loadShipments();

            loadStats();

        },

        error: function (xhr) {

    let msg = "Booking Failed";

    if (xhr.responseText) {
        msg = xhr.responseText;
    }

    showNotification(msg, false);
},

        complete: function () {

            hideLoading();

        }

    });

});


//========================================
// Track Shipment By AWB
//========================================

$("#searchBtn").click(function () {

    let awb = $("#searchAwb").val();

    if (awb == "") {

        alert("Enter AWB Number");

        return;

    }

    showLoading();

    $.ajax({

        url: apiUrl + "/" + awb,

        type: "GET",

        success: function (s) {

            $("#searchResult").html(`

<div class="track-card">

<h3>${s.awbNumber}</h3>

<p><b>Sender :</b> ${s.senderName}</p>

<p><b>Receiver :</b> ${s.receiverName}</p>

<p><b>Origin :</b> ${s.origin}</p>

<p><b>Destination :</b> ${s.destination}</p>

<p><b>Weight :</b> ${s.weightKg} Kg</p>

<p><b>Status :</b> ${s.status}</p>

</div>

`);

        },

        error: function () {

            $("#searchResult").html("<h3>Shipment Not Found</h3>");

        },

        complete: function () {

            hideLoading();

        }

    });

});


//========================================
// Update Shipment Status
//========================================

$(document).on("change", ".statusSelect", function () {

    let awb = $(this).data("awb");

    let status = $(this).val();

    showLoading();

    $.ajax({

        url: apiUrl + "/" + awb,

        type: "PUT",

        contentType: "application/json",

        data: JSON.stringify(status),

        success: function () {

            showNotification("Status Updated Successfully");

            loadShipments();

            loadStats();

        },

        error: function () {

            showNotification("Update Failed", false);

        },

        complete: function () {

            hideLoading();

        }

    });

});


//========================================
// Delete Shipment
//========================================

$(document).on("click", ".delete-btn", function () {

    if (!confirm("Are you sure you want to delete this shipment?"))
        return;

    let id = $(this).data("id");

    showLoading();

    $.ajax({

        url: apiUrl + "/" + id,

        type: "DELETE",

        success: function () {

            showNotification("Shipment Deleted Successfully");

            loadShipments();

            loadStats();

        },

        error: function () {

            showNotification("Delete Failed", false);

        },

        complete: function () {

            hideLoading();

        }

    });

});


//========================================
// Filter Shipments
//========================================

$("#filterStatus").change(function () {

    let status = $(this).val();

    if (status === "All") {

        renderTable(allShipments);

        return;

    }

    let filtered = allShipments.filter(function (s) {

        return s.status === status;

    });

    renderTable(filtered);

});