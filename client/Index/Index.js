document.addEventListener('DOMContentLoaded', () => {
  const baseApiUrl = 'https://localhost:5001/api';
  const form = document.getElementById('loginForm');

  form.addEventListener('submit', async (e) => {
    e.preventDefault();

    const username = document.getElementById('username').value.trim();
    const password = document.getElementById('password').value.trim();

    // Prepare payload matching your LoginViewModel
    const payload = {
      userName: username,
      password: password,
    };

    try {
      const response = await fetch(`${baseApiUrl}/users/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        credentials: 'include',
        body: JSON.stringify(payload),
      });

      if (response.ok) {
        // Login successful, redirect to To do.html
        window.location.href = '../Todo/Todo.html';
      } else {
        // Login failed, show error
        alert('Fel användarnamn eller lösenord.');
      }
    } catch (error) {
      alert('Ett fel uppstod vid inloggning.');
    }
  });
});
