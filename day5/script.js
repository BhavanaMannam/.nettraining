
const loginForm = document.getElementById("loginForm");
const registerForm = document.getElementById("registerForm");
const successMessage = document.getElementById("successMessage");
const welcomeMessage = document.getElementById("welcomeMessage");

// Get registered users from localStorage
function getUsers() {
    return JSON.parse(localStorage.getItem("users")) || [];
}

// Show Login
function showLogin() {
    loginForm.hidden = false;
    registerForm.hidden = true;
    successMessage.hidden = true;
    welcomeMessage.hidden = true;
}

// Show Registration
function showRegister() {
    loginForm.hidden = true;
    registerForm.hidden = false;
    successMessage.hidden = true;
    welcomeMessage.hidden = true;
}

// Registration navigation
document.getElementById("registerLink").addEventListener("click", function(e) {
    e.preventDefault();
    showRegister();
});

// Login navigation
document.getElementById("loginLink").addEventListener("click", function(e) {
    e.preventDefault();
    showLogin();
});

// Registration
registerForm.addEventListener("submit", function(e) {
    e.preventDefault();

    const name = document.getElementById("name").value.trim();
    const email = document.getElementById("email").value.trim();
    const phone = document.getElementById("phone").value.trim();
    const username = document.getElementById("username").value.trim();
    const password = document.getElementById("password").value;
    const confirmPassword = document.getElementById("confirmPassword").value;

    if (password !== confirmPassword) {
        alert("Passwords do not match!");
        return;
    }

    let users = getUsers();

    // Check duplicate username
    if (users.some(user => user.username.toLowerCase() === username.toLowerCase())) {
        alert("Username already exists!");
        return;
    }

    // Check duplicate email
    if (users.some(user => user.email.toLowerCase() === email.toLowerCase())) {
        alert("Email already registered!");
        return;
    }

    // Create user details
    const user = {
        name: name,
        email: email,
        phone: phone,
        username: username,
        password: password
    };

    users.push(user);

    // Store registration details
    localStorage.setItem("users", JSON.stringify(users));

    console.log("Registration Details:", user);
    console.log("All Registered Users:", users);

    // Show success popup
    registerForm.hidden = true;
    successMessage.hidden = false;

    // Return to Login after 3 seconds
    setTimeout(function() {
        successMessage.hidden = true;
        loginForm.hidden = false;

        document.getElementById("loginUsername").value = username;
        registerForm.reset();
    }, 3000);
});

// Login
loginForm.addEventListener("submit", function(e) {
    e.preventDefault();

    const username = document.getElementById("loginUsername").value.trim();
    const password = document.getElementById("loginPassword").value;

    const users = getUsers();

    const loggedUser = users.find(user =>
        user.username.toLowerCase() === username.toLowerCase() &&
        user.password === password
    );

    if (loggedUser) {

        // Store login details
        let loginHistory = JSON.parse(localStorage.getItem("loginHistory")) || [];

        const loginRecord = {
            username: username,
            loginTime: new Date().toLocaleString()
        };

        loginHistory.push(loginRecord);
        localStorage.setItem("loginHistory", JSON.stringify(loginHistory));

        console.log("Login Details:", loginRecord);
        console.log("Login History:", loginHistory);

        loginForm.hidden = true;
        welcomeMessage.hidden = false;

        document.getElementById("welcomeText").textContent =
            "Welcome, " + loggedUser.name + "!";

        loginForm.reset();

    } else {
        alert("Invalid Username or Password!");
    }
});

// Logout
document.getElementById("logoutButton").addEventListener("click", function() {
    showLogin();
});

// Initial page
showLogin();
