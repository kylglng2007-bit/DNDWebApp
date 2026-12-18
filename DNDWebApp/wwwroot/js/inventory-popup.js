(() => {
    const modal = document.getElementById("inventory-modal");
    const content = document.getElementById("inventory-modal-content");
    const status = document.getElementById("inventory-modal-status");
    const opener = document.querySelector("[data-inventory-open]");
    const useConfirmation = document.getElementById("inventory-use-confirmation");
    const useItemName = document.getElementById("inventory-use-item");
    const useDetails = document.getElementById("inventory-use-details");
    const useCancel = document.getElementById("inventory-use-cancel");
    const useAccept = document.getElementById("inventory-use-accept");
    if (!modal || !content || !status || !opener || !useConfirmation || !useItemName || !useDetails || !useCancel || !useAccept) return;

    const setStatus = (message, isError = false) => {
        status.textContent = message;
        status.classList.toggle("is-error", isError);
    };

    const syncCoins = () => {
        const panel = content.querySelector("[data-inventory-gold]");
        if (panel) document.getElementById("inventory-coin-count").textContent = panel.dataset.inventoryGold;
    };

    const syncPlayerStats = panel => {
        const values = {
            health: panel.dataset.playerHealth,
            strength: panel.dataset.playerStrength,
            dexterity: panel.dataset.playerDexterity,
            intelligence: panel.dataset.playerIntelligence,
            constitution: panel.dataset.playerConstitution
        };
        for (const [stat, value] of Object.entries(values)) {
            const element = document.querySelector(`[data-player-stat="${stat}"]`);
            if (value === undefined || !element) return false;
            element.textContent = value;
        }
        return true;
    };

    const getSlotLabel = slot => {
        if (slot.startsWith("bag:")) return `Bag Slot ${slot.slice(4)}`;
        if (slot === "weapon") return "Weapon Slot";
        if (slot === "armor") return "Armor Slot";
        return "inventory";
    };

    const getItemName = element => element?.querySelector(".inventory-item-name")?.textContent.trim() || "Item";

    const getEmptyBagSlot = () => content.querySelector(".inventory-item-card.is-empty[data-inventory-slot]")?.dataset.inventorySlot;

    const confirmConsumableUse = (itemName, slotLabel, effect, trigger) => new Promise(resolve => {
        useItemName.textContent = `${itemName} - ${slotLabel}`;
        useDetails.textContent = effect || "Use this item from your inventory?";
        useConfirmation.hidden = false;
        useAccept.focus();

        const finish = confirmed => {
            useConfirmation.hidden = true;
            useCancel.onclick = null;
            useAccept.onclick = null;
            if (!confirmed) trigger.focus();
            resolve(confirmed);
        };

        useCancel.onclick = () => finish(false);
        useAccept.onclick = () => finish(true);
    });

    const loadPanel = async () => {
        if (!content.firstElementChild) {
            content.innerHTML = '<div class="inventory-loading" role="status">Loading your inventory...</div>';
        }
        try {
            const response = await fetch(modal.dataset.panelUrl, {
                headers: { "X-Requested-With": "XMLHttpRequest" },
                credentials: "same-origin",
                cache: "no-store"
            });
            if (!response.ok) throw new Error("Inventory could not be loaded. Please try again.");
            const panelHtml = await response.text();
            content.innerHTML = panelHtml;
            syncCoins();
            const playerPanel = content.querySelector("[data-player-health]");
            if (playerPanel && !syncPlayerStats(playerPanel)) {
                throw new Error("Inventory loaded, but player stats could not be refreshed.");
            }
            return true;
        } catch (error) {
            if (!content.querySelector(".inventory-panel, .inventory-empty-state")) {
                content.innerHTML = '<div class="inventory-empty-state" role="alert">Inventory could not be loaded. Check your connection and try again.</div>';
            }
            setStatus(error.message, true);
            return false;
        }
    };

    const openModal = async () => {
        modal.hidden = false;
        modal.setAttribute("aria-hidden", "false");
        document.body.classList.add("inventory-modal-open");
        setStatus("Inventory synced with your story. Select an item or equipped slot to manage your gear.");
        await loadPanel();
        modal.querySelector(".inventory-modal-close").focus();
    };

    const closeModal = () => {
        modal.hidden = true;
        modal.setAttribute("aria-hidden", "true");
        document.body.classList.remove("inventory-modal-open");
        opener.focus();
    };

    opener.addEventListener("click", openModal);
    modal.querySelectorAll("[data-inventory-close]").forEach(button => button.addEventListener("click", closeModal));
    document.addEventListener("keydown", event => {
        if (event.key !== "Escape" || modal.hidden) return;
        if (!useConfirmation.hidden) {
            useCancel.click();
            return;
        }
        closeModal();
    });

    let draggedSlot = null;

    modal.addEventListener("dragstart", event => {
        const slot = event.target.closest("[data-inventory-slot][draggable='true']");
        if (!slot) return;
        draggedSlot = slot.dataset.inventorySlot;
        slot.classList.add("is-dragging");
        event.dataTransfer.effectAllowed = "move";
        event.dataTransfer.setData("text/plain", draggedSlot);
    });

    modal.addEventListener("dragend", event => {
        event.target.closest("[data-inventory-slot]")?.classList.remove("is-dragging");
        modal.querySelectorAll(".is-drop-target").forEach(slot => slot.classList.remove("is-drop-target"));
        draggedSlot = null;
    });

    modal.addEventListener("dragover", event => {
        const target = event.target.closest("[data-inventory-slot]");
        if (!target || !draggedSlot || target.dataset.inventorySlot === draggedSlot) return;
        event.preventDefault();
        event.dataTransfer.dropEffect = "move";
        target.classList.add("is-drop-target");
    });

    modal.addEventListener("dragleave", event => {
        event.target.closest("[data-inventory-slot]")?.classList.remove("is-drop-target");
    });

    modal.addEventListener("drop", async event => {
        const target = event.target.closest("[data-inventory-slot]");
        const source = draggedSlot || event.dataTransfer.getData("text/plain");
        if (!target || !source || target.dataset.inventorySlot === source) return;
        event.preventDefault();
        target.classList.remove("is-drop-target");
        const moveForm = content.querySelector("form[data-inventory-move]");
        const token = moveForm?.querySelector("input[name='__RequestVerificationToken']")?.value;
        if (!moveForm || !token) {
            setStatus("Could not verify this inventory move. Refresh the story and try again.", true);
            return;
        }

        const destination = target.dataset.inventorySlot;
        const sourceElement = Array.from(modal.querySelectorAll("[data-inventory-slot]"))
            .find(slot => slot.dataset.inventorySlot === source);
        const itemName = getItemName(sourceElement);
        const sourceLabel = getSlotLabel(source);
        const destinationLabel = getSlotLabel(destination);
        const actionMessage = destination === "weapon" || destination === "armor"
            ? `Equipped ${itemName} from ${sourceLabel} to ${destinationLabel}.`
            : `Moved ${itemName} from ${sourceLabel} to ${destinationLabel}.`;
        const body = new FormData(moveForm);
        body.set("source", source);
        body.set("destination", destination);
        try {
            const response = await fetch(moveForm.action, {
                method: "POST",
                body,
                headers: { "X-Requested-With": "XMLHttpRequest" },
                credentials: "same-origin"
            });
            const result = await response.json();
            if (!response.ok || !result.success) throw new Error(result.message || "Inventory move failed.");
            if (await loadPanel()) setStatus(actionMessage);
        } catch (error) {
            setStatus(error.message || "Inventory move failed. Please try again.", true);
        }
    });

    modal.addEventListener("submit", async event => {
        const form = event.target.closest("form[data-inventory-action]");
        if (!form) return;
        event.preventDefault();
        const submitButton = form.querySelector("button[type='submit']");
        const slot = submitButton?.dataset.inventorySlot;
        const itemName = getItemName(submitButton);
        const action = new URL(form.action, window.location.href).pathname.split("/").pop();
        const slotLabel = slot ? getSlotLabel(slot) : "inventory";
        let actionMessage;

        if (action === "UseConsumable") {
            const effect = submitButton.querySelector(".inventory-item-bonus")?.textContent.trim();
            if (!await confirmConsumableUse(itemName, slotLabel, effect, submitButton)) return;
            actionMessage = `Used ${itemName} from ${slotLabel}.`;
        } else if (action === "EquipWeapon" || action === "EquipArmor") {
            const equipmentSlot = action === "EquipWeapon" ? "Weapon Slot" : "Armor Slot";
            actionMessage = `Equipped ${itemName} from ${slotLabel} to ${equipmentSlot}.`;
        } else if (action === "UnequipWeapon" || action === "UnequipArmor") {
            const equipmentSlot = action === "UnequipWeapon" ? "Weapon Slot" : "Armor Slot";
            const destinationSlot = getEmptyBagSlot();
            actionMessage = `Unequipped ${itemName} from ${equipmentSlot}${destinationSlot ? ` to ${getSlotLabel(destinationSlot)}` : " to your backpack"}.`;
        } else {
            actionMessage = `Updated ${itemName} in ${slotLabel}.`;
        }

        if (submitButton) submitButton.disabled = true;
        setStatus(`${actionMessage.replace(/\.$/, "")}...`);

        try {
            const response = await fetch(form.action, {
                method: "POST",
                body: new FormData(form),
                headers: { "X-Requested-With": "XMLHttpRequest" },
                credentials: "same-origin"
            });
            const result = await response.json();
            if (!response.ok || !result.success) throw new Error(result.message || "Inventory update failed.");
            if (await loadPanel()) {
                setStatus(actionMessage);
            } else if (submitButton) {
                submitButton.disabled = false;
            }
        } catch (error) {
            setStatus(error.message || "Inventory update failed. Please try again.", true);
            if (submitButton) submitButton.disabled = false;
        }
    });
})();
