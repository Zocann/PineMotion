$(document).ready(function () {
    let initialSpz = $("#Spz").val().trim();
    console.log(initialSpz);

    if (initialSpz.length > 6) {
        $("#spzFeedback").text("SPZ nezměněna").css("color", "gray");
        $("#formSubmit").prop("disabled", false);
    } else {
        $("#spzFeedback").text("Vyžadovaných znaků: " + (7 - initialSpz.length)).css("color", "red");
        $("#formSubmit").prop("disabled", true);
    }

    $('#Spz').on("input", function () {
        let spz = $(this).val().trim().toUpperCase();

        // Trigger only when length is 8 or 9 characters
        if (spz.length >= 7 && spz.length <= 9) {
            // Validate correct SPZ characters
            if (/[^A-Z0-9]/.test(spz) || /[GOQW]/.test(spz) || !/\d/.test(spz)) {
                $("#spzFeedback").text("Neplatné znaky SPZ.").css("color", "red");
                $("#formSubmit").prop("disabled", false);
            } else {
                $.ajax({
                    url: "/Car/ValidateSpz",
                    type: "GET",
                    data: {spz: spz},
                    success: function (response) {
                        if (response) {
                            $("#spzFeedback").text("SPZ je k dispozici.").css("color", "green");
                            $("#formSubmit").prop("disabled", false);
                        } else if (spz === initialSpz) {
                            $("#spzFeedback").text("SPZ nezměněna.").css("color", "gray");
                            $("#formSubmit").prop("disabled", false);
                        } else {
                            $("#spzFeedback").text("Tato SPZ již v databázi existuje.").css("color", "red");
                            $("#formSubmit").prop("disabled", true);
                        }
                    },
                    error: function () {
                        $("#spzFeedback").text("Error checking SPZ.").css("color", "orange");
                    }
                });
            }
        } else {
            $("#spzFeedback").text("Vyžadovaných znaků: " + (7 - spz.length)).css("color", "red");
            $("#formSubmit").prop("disabled", true);
        }
    });
});