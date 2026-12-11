(() => {
    const ticketId = window.helpDeskTicketId;
    const messages = document.getElementById("chatMessages");
    const form = document.getElementById("chatForm");
    const input = document.getElementById("chatInput");
    const error = document.getElementById("chatError");
    if (!ticketId || !form || typeof signalR === "undefined") return;
    const connection = new signalR.HubConnectionBuilder().withUrl("/hubs/chat").withAutomaticReconnect().build();
    connection.on("ReceiveMessage", (sender, message, time) => {
        const item = document.createElement("div"); item.className = "chat-message";
        const name = document.createElement("b"); name.textContent = sender;
        const body = document.createElement("p"); body.textContent = message;
        const stamp = document.createElement("small"); stamp.textContent = time;
        item.append(name, body, stamp); messages.appendChild(item); messages.scrollTop = messages.scrollHeight;
    });
    connection.start().then(() => connection.invoke("JoinTicket", ticketId))
        .catch(e => error.textContent = "Chat connection failed: " + e.message);
    form.addEventListener("submit", async e => {
        e.preventDefault(); const value = input.value.trim(); if (!value) return;
        try { await connection.invoke("SendMessage", ticketId, value); input.value = ""; error.textContent = ""; }
        catch (e) { error.textContent = e.message; }
    });
})();