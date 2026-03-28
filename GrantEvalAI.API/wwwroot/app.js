const state = {
    token: localStorage.getItem("grant_eval_token") || "",
    user: JSON.parse(localStorage.getItem("grant_eval_user") || "null"),
    editingId: null
};

const elements = {
    authSection: document.getElementById("authSection"),
    authMessage: document.getElementById("authMessage"),
    applicationMessage: document.getElementById("applicationMessage"),
    healthStatus: document.getElementById("healthStatus"),
    sessionBadge: document.getElementById("sessionBadge"),
    applicationsList: document.getElementById("applicationsList"),
    formTitle: document.getElementById("formTitle"),
    loginForm: document.getElementById("loginForm"),
    registerForm: document.getElementById("registerForm"),
    loginTabButton: document.getElementById("loginTabButton"),
    registerTabButton: document.getElementById("registerTabButton"),
    applicationForm: document.getElementById("applicationForm"),
    cancelEditButton: document.getElementById("cancelEditButton"),
    refreshApplicationsButton: document.getElementById("refreshApplicationsButton"),
    logoutButton: document.getElementById("logoutButton"),
    goToAuthButton: document.getElementById("goToAuthButton"),
    applicationId: document.getElementById("applicationId"),
    title: document.getElementById("title"),
    sector: document.getElementById("sector"),
    problemStatement: document.getElementById("problemStatement"),
    objectives: document.getElementById("objectives"),
    targetBeneficiaries: document.getElementById("targetBeneficiaries"),
    proposedActivities: document.getElementById("proposedActivities"),
    expectedImpact: document.getElementById("expectedImpact"),
    budgetSummary: document.getElementById("budgetSummary"),
    timeline: document.getElementById("timeline")
};

document.addEventListener("DOMContentLoaded", async () => {
    bindEvents();
    updateSessionUi();
    await loadHealth();

    if (state.token) {
        await refreshSession();
        await loadApplications();
    }
});

function bindEvents() {
    elements.loginTabButton.addEventListener("click", () => showAuthTab("login"));
    elements.registerTabButton.addEventListener("click", () => showAuthTab("register"));
    elements.loginForm.addEventListener("submit", handleLogin);
    elements.registerForm.addEventListener("submit", handleRegister);
    elements.applicationForm.addEventListener("submit", handleApplicationSubmit);
    elements.cancelEditButton.addEventListener("click", resetApplicationForm);
    elements.refreshApplicationsButton.addEventListener("click", loadApplications);
    elements.logoutButton.addEventListener("click", logout);
    elements.goToAuthButton.addEventListener("click", () => {
        elements.authSection.scrollIntoView({ behavior: "smooth", block: "start" });
    });
}

function showAuthTab(tab) {
    const showLogin = tab === "login";
    elements.loginTabButton.classList.toggle("active", showLogin);
    elements.registerTabButton.classList.toggle("active", !showLogin);
    elements.loginForm.classList.toggle("hidden", !showLogin);
    elements.registerForm.classList.toggle("hidden", showLogin);
}

async function loadHealth() {
    try {
        const response = await fetch("/api/Health");
        if (!response.ok) {
            throw new Error("Health endpoint unavailable");
        }

        const data = await response.json();
        elements.healthStatus.textContent = data.message;
    } catch (error) {
        elements.healthStatus.textContent = "API unavailable";
    }
}

async function handleRegister(event) {
    event.preventDefault();

    const payload = {
        fullName: document.getElementById("registerFullName").value.trim(),
        email: document.getElementById("registerEmail").value.trim(),
        password: document.getElementById("registerPassword").value
    };

    const response = await fetch("/api/Auth/register", createJsonRequest("POST", payload));
    const data = await response.json().catch(() => ({}));

    if (!response.ok || !data.success) {
        setStatus(elements.authMessage, data.message || "Registration failed.", "error");
        return;
    }

    persistSession(data.data);
    setStatus(elements.authMessage, "Registration completed. You are now signed in.", "success");
    elements.registerForm.reset();
    showAuthTab("login");
    updateSessionUi();
    await loadApplications();
}

async function handleLogin(event) {
    event.preventDefault();

    const payload = {
        email: document.getElementById("loginEmail").value.trim(),
        password: document.getElementById("loginPassword").value
    };

    const response = await fetch("/api/Auth/login", createJsonRequest("POST", payload));
    const data = await response.json().catch(() => ({}));

    if (!response.ok || !data.success) {
        setStatus(elements.authMessage, data.message || "Login failed.", "error");
        return;
    }

    persistSession(data.data);
    setStatus(elements.authMessage, "Login successful.", "success");
    elements.loginForm.reset();
    updateSessionUi();
    await loadApplications();
}

async function refreshSession() {
    const response = await fetch("/api/Auth/me", createAuthorizedRequest("GET"));

    if (response.status === 401) {
        logout();
        return;
    }

    if (!response.ok) {
        return;
    }

    const data = await response.json();
    state.user = {
        fullName: data.fullName,
        email: data.email,
        role: data.role,
        userId: data.userId
    };
    localStorage.setItem("grant_eval_user", JSON.stringify(state.user));
    updateSessionUi();
}

async function loadApplications() {
    if (!state.token) {
        elements.applicationsList.className = "application-list empty-state";
        elements.applicationsList.textContent = "Login to load your applications.";
        return;
    }

    const response = await fetch("/api/Applications", createAuthorizedRequest("GET"));

    if (response.status === 401) {
        logout();
        return;
    }

    const data = await response.json().catch(() => []);
    renderApplications(Array.isArray(data) ? data : []);
}

async function handleApplicationSubmit(event) {
    event.preventDefault();

    if (!state.token) {
        setStatus(elements.applicationMessage, "Login first to manage applications.", "error");
        return;
    }

    const payload = collectApplicationPayload();
    const isEditing = Boolean(state.editingId);
    const url = isEditing ? `/api/Applications/${state.editingId}` : "/api/Applications";
    const method = isEditing ? "PUT" : "POST";

    const response = await fetch(url, createAuthorizedRequest(method, payload));
    const data = await response.json().catch(() => null);

    if (!response.ok) {
        setStatus(elements.applicationMessage, "Unable to save the application.", "error");
        return;
    }

    setStatus(
        elements.applicationMessage,
        isEditing ? "Application updated successfully." : "Application created successfully.",
        "success"
    );

    resetApplicationForm();
    await loadApplications();
}

function collectApplicationPayload() {
    return {
        title: elements.title.value.trim(),
        sector: elements.sector.value.trim(),
        problemStatement: elements.problemStatement.value.trim(),
        objectives: elements.objectives.value.trim(),
        targetBeneficiaries: elements.targetBeneficiaries.value.trim(),
        proposedActivities: elements.proposedActivities.value.trim(),
        expectedImpact: elements.expectedImpact.value.trim(),
        budgetSummary: elements.budgetSummary.value.trim(),
        timeline: elements.timeline.value.trim()
    };
}

function renderApplications(applications) {
    if (!applications.length) {
        elements.applicationsList.className = "application-list empty-state";
        elements.applicationsList.textContent = "No applications yet. Create your first one from the form.";
        return;
    }

    elements.applicationsList.className = "application-list";
    elements.applicationsList.innerHTML = applications.map((application) => `
        <article class="application-card">
            <div class="application-card-top">
                <div>
                    <h4>${escapeHtml(application.title)}</h4>
                    <p>${escapeHtml(application.sector)} | Submitted by user #${application.submittedByUserId}</p>
                </div>
                <span class="pill">${escapeHtml(application.status)}</span>
            </div>
            <p>${escapeHtml(application.problemStatement)}</p>
            <div class="card-actions">
                <button class="secondary-button" type="button" data-action="edit" data-id="${application.id}">Edit</button>
                <button class="secondary-button" type="button" data-action="delete" data-id="${application.id}">Delete</button>
            </div>
        </article>
    `).join("");

    elements.applicationsList.querySelectorAll("[data-action='edit']").forEach((button) => {
        button.addEventListener("click", () => startEdit(applications.find((item) => item.id === Number(button.dataset.id))));
    });

    elements.applicationsList.querySelectorAll("[data-action='delete']").forEach((button) => {
        button.addEventListener("click", () => deleteApplication(Number(button.dataset.id)));
    });
}

function startEdit(application) {
    if (!application) {
        return;
    }

    state.editingId = application.id;
    elements.formTitle.textContent = "Edit application";
    elements.cancelEditButton.classList.remove("hidden");
    elements.applicationId.value = application.id;
    elements.title.value = application.title || "";
    elements.sector.value = application.sector || "";
    elements.problemStatement.value = application.problemStatement || "";
    elements.objectives.value = application.objectives || "";
    elements.targetBeneficiaries.value = application.targetBeneficiaries || "";
    elements.proposedActivities.value = application.proposedActivities || "";
    elements.expectedImpact.value = application.expectedImpact || "";
    elements.budgetSummary.value = application.budgetSummary || "";
    elements.timeline.value = application.timeline || "";

    window.scrollTo({ top: document.querySelector(".workspace-panel").offsetTop - 24, behavior: "smooth" });
}

async function deleteApplication(id) {
    if (!state.token) {
        return;
    }

    const confirmed = window.confirm("Delete this application?");
    if (!confirmed) {
        return;
    }

    const response = await fetch(`/api/Applications/${id}`, createAuthorizedRequest("DELETE"));
    if (!response.ok) {
        setStatus(elements.applicationMessage, "Unable to delete the application.", "error");
        return;
    }

    if (state.editingId === id) {
        resetApplicationForm();
    }

    setStatus(elements.applicationMessage, "Application deleted successfully.", "success");
    await loadApplications();
}

function resetApplicationForm() {
    state.editingId = null;
    elements.formTitle.textContent = "Create application";
    elements.cancelEditButton.classList.add("hidden");
    elements.applicationForm.reset();
    elements.applicationId.value = "";
}

function updateSessionUi() {
    if (state.user && state.token) {
        elements.sessionBadge.textContent = `${state.user.fullName} | ${state.user.role}`;
        elements.logoutButton.classList.remove("hidden");
        setStatus(elements.applicationMessage, "You are connected. Create or manage your applications.", "success");
        return;
    }

    elements.sessionBadge.textContent = "Not logged in";
    elements.logoutButton.classList.add("hidden");
    setStatus(elements.applicationMessage, "Login required to create or manage applications.", "neutral");
}

function persistSession(authData) {
    state.token = authData.token;
    state.user = {
        fullName: authData.fullName,
        email: authData.email,
        role: authData.role
    };

    localStorage.setItem("grant_eval_token", state.token);
    localStorage.setItem("grant_eval_user", JSON.stringify(state.user));
}

function logout() {
    state.token = "";
    state.user = null;
    state.editingId = null;

    localStorage.removeItem("grant_eval_token");
    localStorage.removeItem("grant_eval_user");

    resetApplicationForm();
    updateSessionUi();
    setStatus(elements.authMessage, "Session cleared. Login again to continue.", "neutral");
    elements.applicationsList.className = "application-list empty-state";
    elements.applicationsList.textContent = "Login to load your applications.";
}

function createJsonRequest(method, body) {
    return {
        method,
        headers: {
            "Content-Type": "application/json",
            "Accept": "application/json"
        },
        body: JSON.stringify(body)
    };
}

function createAuthorizedRequest(method, body) {
    const headers = {
        "Accept": "application/json",
        "Authorization": `Bearer ${state.token}`
    };

    if (body) {
        headers["Content-Type"] = "application/json";
    }

    return {
        method,
        headers,
        body: body ? JSON.stringify(body) : undefined
    };
}

function setStatus(element, message, type) {
    element.textContent = message;
    element.className = `status-box ${type}`;
}

function escapeHtml(value) {
    return String(value ?? "")
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#39;");
}
