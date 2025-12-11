var Workshop = (function () {

    function onLoad(executionContext) {
        var formContext = executionContext.getFormContext();
        formContext.getAttribute("educo_date").addOnChange(validateDate);
    }

    function onSave(executionContext) {
        var formContext = executionContext.getFormContext();
        var isValid = validateDate(executionContext, false);

        if (!isValid) {
            executionContext.getEventArgs().preventDefault();
        }
    }

    function validateDate(executionContext, showNotification = true) {
        var formContext = executionContext.getFormContext();
        var dateAttr = formContext.getAttribute("educo_date");
        var value = dateAttr?.getValue();

        if (!value) {
            formContext.ui.clearFormNotification("dateValidation");
            return true;
        }

        // Compare only dates (ignore time)
        var today = new Date();
        today.setHours(0, 0, 0, 0);

        var selected = new Date(value);
        selected.setHours(0, 0, 0, 0);

        if (selected < today) {
            if (showNotification) {
                formContext.ui.setFormNotification(
                    "Date must be set in the future",
                    "ERROR",
                    "dateValidation"
                );
            }
            return false;
        }

        formContext.ui.clearFormNotification("dateValidation");
        return true;
    }

    return {
        onLoad: onLoad,
        onSave: onSave,
        validateDate: validateDate
    };
})();
