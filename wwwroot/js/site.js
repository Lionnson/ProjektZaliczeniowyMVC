const hours = document.querySelector("#TimeSlotId");

if (hours) {
    const date = document.querySelector("#Date");
    const slots = Array.from(hours.querySelectorAll("option[data-date]"));
    const message = document.querySelector("#availability");
    const submit = hours.form.querySelector("button");
    const placeholder = hours.options[0];

    function updateHours() {
        const selected = hours.value;
        const available = slots.filter(option => option.dataset.date === date.value);
        hours.replaceChildren(placeholder, ...available);
        hours.value = available.some(option => option.value === selected) ? selected : "";
        hours.disabled = submit.disabled = available.length === 0;
        if (!slots.length) {
            message.textContent = "Brak dostępnych terminów.";
        } else if (!date.value) {
            message.textContent = "Wybierz datę.";
        } else {
            message.textContent = available.length ? "" : "Brak dostępnych terminów w tym dniu.";
        }
    }

    if (!date.value && slots.length) date.value = slots[0].dataset.date;
    date.addEventListener("change", updateHours);
    updateHours();
}

for (const form of document.forms) {
    form.addEventListener("submit", event => {
        if (form.dataset.confirm && !window.confirm(form.dataset.confirm)) event.preventDefault();
    });

    for (const field of form.querySelectorAll("input:not([type=hidden]), select, textarea")) {
        const validate = () => {
            field.setCustomValidity("");
            if (field.validity.valueMissing || (field.required && !field.value.trim())) {
                field.setCustomValidity("Wypełnij to pole.");
            } else if (field.validity.typeMismatch) {
                field.setCustomValidity("Podaj poprawny adres e-mail.");
            } else if (field.validity.rangeUnderflow) {
                field.setCustomValidity("Wybierz dzisiejszą lub późniejszą datę.");
            } else if (field.name === "PhoneNumber" && !/^\+?[0-9](?:[ -]?[0-9]){8,14}$/.test(field.value.trim())) {
                field.setCustomValidity("Wpisz od 9 do 15 cyfr, np. 501 234 567.");
            } else if (field.name === "CustomerName" && !/^\p{L}[\p{L}.'’\-]*( +\p{L}[\p{L}.'’\-]*)+$/u.test(field.value.trim())) {
                field.setCustomValidity("Podaj imię i nazwisko.");
            } else if (field.name === "Price" && (!/^\d{1,5}(,\d{1,2})?$/.test(field.value) || Number(field.value.replace(",", ".")) <= 0)) {
                field.setCustomValidity("Podaj dodatnią cenę, np. 45,50.");
            } else if (field.name === "ConfirmPassword" && field.value !== form.elements.Password.value) {
                field.setCustomValidity("Hasła muszą być takie same.");
            }
        };
        field.addEventListener("invalid", validate);
        field.addEventListener("input", validate);
        field.addEventListener("change", validate);
        if (field.name === "ConfirmPassword") form.elements.Password.addEventListener("input", validate);
    }
}
