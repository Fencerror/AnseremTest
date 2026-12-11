const apiUrl = window.location.protocol === "https:"
    ? "https://localhost:7299/api/mail/create"
    : "http://localhost:5129/api/mail/create";

const form = document.getElementById("emailForm");
const status = document.getElementById("status");
const submitButton = document.getElementById("submitButton");
const resetButton = document.getElementById("resetButton");
const exampleButton = document.getElementById("exampleButton");

form.addEventListener("submit", async function (event) {
    event.preventDefault();

    const mail = {
        from: form.elements.from.value,
        to: form.elements.to.value,
        copy: form.elements.copy.value,
        blindCopy: form.elements.blindCopy.value,
        title: form.elements.title.value,
        body: form.elements.body.value
    };

    submitButton.disabled = true;
    resetButton.disabled = true;
    exampleButton.disabled = true;
    submitButton.textContent = "Обработка...";
    status.textContent = "";
    status.dataset.state = "";

    try {
        const response = await fetch(apiUrl, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(mail)
        });

        if (response.ok) {
            const result = await response.json();
            form.elements.copy.value = result.copy;
            status.textContent = "Copy обновлено.";
            status.dataset.state = "success";
        } else {
            const error = await response.json().catch(() => null);
            status.textContent = error && error.error
                ? error.error
                : "Не удалось обработать письмо. Проверьте введённые данные.";
            status.dataset.state = "error";
        }
    } catch {
        status.textContent = "Не удалось связаться с сервером. Проверьте, что WebApi запущен.";
        status.dataset.state = "error";
    } finally {
        submitButton.disabled = false;
        resetButton.disabled = false;
        exampleButton.disabled = false;
        submitButton.textContent = "Обработать письмо";
    }
});

form.addEventListener("reset", function () {
    status.textContent = "";
    status.dataset.state = "";
});

exampleButton.addEventListener("click", function () {
    form.elements.from.value = "sender@example.com";
    form.elements.to.value = "employee@alfa.com";
    form.elements.copy.value = "manager@example.com";
    form.elements.blindCopy.value = "";
    form.elements.title.value = "Проверка копии";
    form.elements.body.value = "Тестовое письмо для проверки правил.";
    status.textContent = "Пример заполнен. Можно отправить письмо на обработку.";
    status.dataset.state = "";
});
