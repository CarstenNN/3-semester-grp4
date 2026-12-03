let selectedOutcome = "";
let selectedSelection = "";

function placeBet(outcome, selection) {
    selectedOutcome = outcome;
    selectedSelection = selection;

    const dialog = document.getElementById("bet-dialog");
    const amountInput = document.getElementById("bet-amount");

    document.getElementById("bet-title").textContent = `Placer bet på ${outcome}`;
    document.getElementById("bet-error").textContent = "";
    amountInput.value = "";
    dialog.showModal();
    amountInput.focus();
}

const betForm = document.getElementById("bet-form");

if (betForm) {
    document.querySelectorAll("[data-place-bet]").forEach((button) => {
        button.addEventListener("click", () => {
            placeBet(button.dataset.placeBet, button.dataset.selection);
        });
    });

    document.getElementById("cancel-bet").addEventListener("click", () => {
        document.getElementById("bet-dialog").close();
    });

    betForm.addEventListener("submit", async (event) => {
        event.preventDefault();

        const form = event.currentTarget;
        const amountInput = document.getElementById("bet-amount");
        const confirmButton = form.querySelector('button[type="submit"]');
        const amount = Number(amountInput.value);

        if (!Number.isFinite(amount) || amount <= 0) {
            amountInput.setCustomValidity("Tilføj en værdi større end 0.");
            amountInput.reportValidity();
            return;
        }

        amountInput.setCustomValidity("");
        confirmButton.disabled = true;
        document.getElementById("bet-error").textContent = "";

        const token = form.querySelector('input[name="__RequestVerificationToken"]').value;

        try {
            const response = await fetch("/Home/PlaceBet", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": token
                },
                body: JSON.stringify({
                    matchId: 1,
                    amount,
                    selection: selectedSelection
                })
            });

            const data = await response.json();

            if (!response.ok) {
                throw new Error(data.error || "Det skete en fejl ved placering af bet.");
            }

            document.getElementById("bet-dialog").close();
            document.getElementById("result").textContent =
                `Du har placeret et bet på ${selectedOutcome}. Held og lykke!`;
        } catch (error) {
            document.getElementById("bet-error").textContent =
                error instanceof Error ? error.message : "En ikke ventet fejl opstod.";
        } finally {
            confirmButton.disabled = false;
        }
    });
}
