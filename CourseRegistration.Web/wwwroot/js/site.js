document.addEventListener("submit", async function (event) {
    var form = event.target;

    if (!form.matches("form[data-ajax-form]")) {
        return;
    }

    event.preventDefault();

    if (form.dataset.submitting === "true") {
        return;
    }

    form.dataset.submitting = "true";

    var formData = new FormData(form);
    var submitButton = form.querySelector('button[type="submit"]');

    if (submitButton) {
        submitButton.disabled = true;
    }

    try {
        var response = await fetch(form.action, {
            method: "POST",
            body: formData
        });

        if (response.redirected) {
            window.location.assign(response.url);
            return;
        }

        if (!response.ok) {
            throw new Error("Request failed.");
        }

        var html = await response.text();
        var documentResult = new DOMParser().parseFromString(html, "text/html");
        var updatedForm = documentResult.querySelector("form[data-ajax-form]");

        if (!updatedForm) {
            throw new Error("Form could not be retrieved.");
        }

        updatedForm.querySelectorAll('input[type="password"]').forEach(function (input) {
            input.removeAttribute("value");
            input.value = "";
        });

        form.replaceWith(updatedForm);
    }
    catch (error) {
        alert("The submission could not be confirmed. Check the page before trying again.");
    }
    finally {
        form.dataset.submitting = "false";

        if (submitButton) {
            submitButton.disabled = false;
        }
    }
});