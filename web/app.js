const API = "http://localhost:5180/api/users";

async function loadUsers() {
  const res = await fetch(API);
  const data = await res.json();
  const list = document.getElementById("userList");
  list.innerHTML = "";
  data.forEach(u => {
    const li = document.createElement("li");
    li.textContent = `${u.name} (${u.email})`;
    list.appendChild(li);
  });
}
