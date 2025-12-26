// wwwroot/js/reservation.js
$(document).ready(function () {
    $('#reservationForm').on('submit', function (e) {
        e.preventDefault();

        //var formData = {
        //    NameSurname: $('#name').val(),
        //    Email: $('#email').val(),
        //    PhoneNumber: $('#phone').val(),
        //    ReservationDate: $('#date').val(),
        //    ReservationTime: $('#time').val(),
        //    CountOfPeople: $('#people').val(),
        //    Message: $('textarea[name="message"]').val()
        //};

        var formData = {
            NameSurname: $('#name').val(),
            Email: $('#email').val(),
            PhoneNumber: $('#phone').val(),
            ReservationDate: $('#date').val(),
            ReservationTime: $('#time').val(),
            CountOfPeople: $('#people').val(),
            Message: $('#form-message').val()
        };

        $.ajax({
            url: '/Default/Reservation',
            type: 'POST',
            data: formData,
            dataType: 'html',
            success: function (result) {
                //console.log("Success : ");
                //console.log(result);
                //$('.reservation-form-bg').html(result);

                // Hata mesajı var mı kontrol et
                if ($(result).find('.error-message').length > 0) {
                    // Hata durumu
                    //alert('Rezervasyon başarısız!');
                } else {
                    // Başarı durumu
                    //alert('Rezervasyon başarılı!');
                }
            },
            error: function (result) {
                //console.log("errorResult : ");
                //console.log(result);
                //alert('Sunucu hatası!');
            }
        });
    });
});