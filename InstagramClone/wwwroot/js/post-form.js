$(function () {
    const $input = $("#MediaFile");
    const $img = $(".cover-preview");
    const $video = $(".video-preview");

    const imageExtensions = ["jpg", "jpeg", "png", "webp"];
    const videoExtensions = ["mp4"];

    function resetPreview() {
        $img.addClass("d-none").attr("src", "");
        $video.addClass("d-none").attr("src", "");
    }

    function showPreview($element, url) {
        $element.attr("src", url).removeClass("d-none");

        $element.on("load loadeddata", function () {
            URL.revokeObjectURL(url);
        });
    }

    $input.on("change", function () {
        const file = this.files?.[0];

        resetPreview();

        if (!file) return;

        const url = URL.createObjectURL(file);

        if (file.type?.startsWith("image/")) {
            showPreview($img, url);
            return;
        }

        if (file.type?.startsWith("video/")) {
            showPreview($video, url);
            return;
        }

        const ext = file.name.split(".").pop()?.toLowerCase();

        if (imageExtensions.includes(ext)) {
            showPreview($img, url);
        } else if (videoExtensions.includes(ext)) {
            showPreview($video, url);
        }
    });
});