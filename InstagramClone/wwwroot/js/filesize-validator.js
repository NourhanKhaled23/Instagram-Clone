$.validator.addMethod("filesize", function (value, element, param) {
    if (this.optional(element) || !element.files || !element.files.length) {
        return true;
    }

    return element.files[0].size <= param;
});

$.validator.addMethod("extension", function (value, element, param) {
    if (this.optional(element) || !value) {
        return true;
    }

    var normalized = (param || "")
        .toString()
        .toLowerCase()
        .replace(/\./g, "")
        .replace(/\|/g, ",");

    var allowed = normalized.split(",").filter(function (x) { return x; });
    var extension = value.split(".").pop().toLowerCase();

    return allowed.indexOf(extension) !== -1;
});
