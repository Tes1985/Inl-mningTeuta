document.addEventListener('DOMContentLoaded', () => {
  listItems();
  checkIfAdmin();

  document.querySelector('#logout').addEventListener('click', Logout);
  document.querySelector('#itemform').addEventListener('submit', AddItem);
});

const itemList = document.querySelector('#itemlist');
const baseApiUrl = 'https://localhost:5001/api';

async function checkIfAdmin() {
  try {
    const res = await fetch(`${baseApiUrl}/users/me`, {
      credentials: 'include',
    });
    if (!res.ok) return;

    const json = await res.json();
    const roles = (json?.data?.roles ?? []).map((r) => r.toLowerCase());

    if (roles.includes('admin')) {
      document.getElementById('adminSection').style.display = 'block';
      setupRegisterForm();
    }
  } catch (err) {
    console.error('Admin check failed', err);
  }
}

function setupRegisterForm() {
  const form = document.getElementById('registerForm');
  form.addEventListener('submit', async (e) => {
    e.preventDefault();

    const payload = {
      firstName: document.getElementById('firstName').value.trim(),
      lastName: document.getElementById('lastName').value.trim(),
      userName: document.getElementById('userName').value.trim(),
      email: document.getElementById('email').value.trim(),
      password: document.getElementById('password').value,
    };

    try {
      const res = await fetch(`${baseApiUrl}/users/register`, {
        method: 'POST',
        credentials: 'include',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload),
      });

      if (res.ok) {
        alert('Användare skapad');
        form.reset();
      } else {
        const text = await res.text();
        console.error('Registrering misslyckades:', res.status, text);
        alert('Kunde inte skapa användare.');
      }
    } catch (err) {
      console.error(err);
      alert('Ett fel uppstod.');
    }
  });
}

async function listItems() {
  const response = await fetch(`${baseApiUrl}/items`, {
    method: 'GET',
    credentials: 'include',
  });

  if (response.ok) {
    const result = await response.json();
    console.log('API response:', result);

    if (result.data) {
      displayItems(result.data);
    } else {
      itemList.innerHTML = '<p>Du har inga uppgifter att göra!</p>';
    }
  } else {
    if (response.status === 401)
      alert('Du är inte inloggad eller saknar behörighet.');
  }
}

function displayItems(items) {
  itemList.innerHTML = '';

  for (let item of items) {
    const div = document.createElement('div');
    div.textContent = item.object;

    const editBtn = document.createElement('button');
    editBtn.textContent = 'Ändra';
    editBtn.style.marginLeft = '10px';
    editBtn.addEventListener('click', () => {
      const newObject = prompt('Ny text för uppgiften:', item.object);
      if (newObject && newObject.trim()) {
        updateItem(item.id, newObject.trim());
      }
    });

    const deleteBtn = document.createElement('button');
    deleteBtn.textContent = 'Ta bort';
    deleteBtn.style.marginLeft = '10px';

    deleteBtn.addEventListener('click', () => DeleteItem(item.id));

    div.appendChild(editBtn);
    div.appendChild(deleteBtn);

    itemList.appendChild(div);
  }
}

async function AddItem(e) {
  e.preventDefault();
  const task = document.querySelector('#taskInput');

  try {
    const response = await fetch(`${baseApiUrl}/items/create`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ Object: task.value }),
      credentials: 'include',
    });

    if (response.ok) {
      task.value = '';
      await listItems();
    } else {
      alert('Något gick fel vid tilläggning av uppgift.');
    }
  } catch (error) {
    alert('Ett fel uppstod vid tilläggning av uppgift.');
  }
}

async function Logout() {
  const response = await fetch(`${baseApiUrl}/users/logout`, {
    method: 'POST',
    credentials: 'include',
  });

  if (response.ok) {
    window.location.href = '../Index/Index.html';
  } else {
    alert('Logout failed');
  }
}

async function DeleteItem(id) {
  if (!confirm('Är du säker på att du vill ta bort uppgiften?')) return;

  try {
    const response = await fetch(`${baseApiUrl}/items/${id}`, {
      method: 'DELETE',
      credentials: 'include',
    });

    if (response.ok) {
      listItems();
    } else {
      alert('Kunde inte ta bort uppgiften.');
    }
  } catch (error) {
    console.error(error);
    alert('Ett fel uppstod vid borttagning.');
  }
}

async function updateItem(id, newTask) {
  const response = await fetch(`${baseApiUrl}/items/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    credentials: 'include',
    body: JSON.stringify({ Object: newTask }),
  });
  if (response.ok) {
    listItems(); // uppdatera listan
  } else {
    alert('Kunde inte uppdatera posten');
  }
}
