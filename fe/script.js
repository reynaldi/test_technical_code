const apiUrl = "https://localhost:7213/api"
const timeSelector = document.getElementById("time");
const durationSelector = document.getElementById("duration");
const message = document.getElementById("message");
const schedule = document.getElementById("schedule");

for (let hour = 7; hour <= 16; hour++) {
    for (let min = 0; min < 60; min += 15) {
        const label = `${String(hour).padStart(2, "0")}:${String(min).padStart(2, "0")}`;
        if (hour === 16 && min > 30) break;
        const option = new Option(label, label);
        timeSelector.add(option);
    }
}

[15, 30, 45, 60, 90, 120].forEach((d) => {
    durationSelector.add(new Option(`${d} minutes`, d));
});

async function loadSchedules() {
    const res = await fetch(`${apiUrl}/booking/rooms`);
    const rooms = await res.json();

    let html = "";

   

    rooms.forEach((room) =>{
        html += `<h4>${room.name} (Max ${room.capacity})`;
        html += `<table><tr><th>Name</th><th>Start</th><th>End</th></tr>`;
        room.bookings.forEach((b) => {
            html += `<tr><td>${b.name}</td><td>${b.startTime}</td><td>${b.endTime}</td></tr>`
        });
        html += `</table>`;
    });
    schedule.innerHTML = html;
}

loadSchedules();

document.getElementById("booking").addEventListener("submit", async (e) => {
    e.preventDefault();

    const name = document.getElementById("name");
    const [h, m] = timeSelector.value.split(":");
    const date = new Date();
    const people = document.getElementById("people");

    const body = {
        name: name.value,
        startTime: date,
        durationMinutes: parseInt(durationSelector.value),
        people: parseInt(people.value)
    };

    const res = await fetch(`${apiUrl}/booking/bookings`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body),
    });

    const data = await res.json();
    if (res.ok) {
        message.textContent = data.message;
    } else {
        message.innerHTML = `${data.message}`;
        if (data.suggestion) {
        const suggestion = new Date(data.suggestion).toLocaleTimeString([], {hour: '2-digit', minute:'2-digit'});
        message.innerHTML += ` — Try <span class="suggestion">${suggestion}</span>`;
        document.querySelector(".suggestion").addEventListener("click", () => {
            timeSelector.value = suggestion;
        });
        }
    }

    loadSchedules();
});