// Example AJAX POST for Razor Pages or MVC
$(document).ready(function () {
    $('#galleryForm').on('submit', function (e) {
        e.preventDefault();

        $.ajax({
            url: $(this).attr('action'), // e.g. "/Default/GalleryPost" or Razor Page handler
            type: 'POST',
            data: $(this).serialize(),
            success: function (response) {
                // Handle the response (e.g., update a div with new content)
                $('#galleryResult').html(response);
            },
            error: function (xhr) {
                // Optionally handle errors
                alert('An error occurred: ' + xhr.statusText);
            }
        });
    });
});