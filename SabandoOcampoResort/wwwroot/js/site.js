// Sidebar toggle
document.addEventListener('DOMContentLoaded', function () {
    const toggle = document.getElementById('sidebarToggle');
    const sidebar = document.getElementById('sidebar');

    if (toggle && sidebar) {
        toggle.addEventListener('click', function () {
            sidebar.classList.toggle('open');
        });
    }

    // Auto-dismiss alerts after 4 seconds
    const alerts = document.querySelectorAll('.toast-alert');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            bsAlert.close();
        }, 4000);
    });

    // Set today's date as minimum for date inputs
    const dateInputs = document.querySelectorAll('input[type="date"]');
    const today = new Date().toISOString().split('T')[0];
    dateInputs.forEach(function (input) {
        if (!input.value && !input.dataset.notoday) {
            input.setAttribute('min', today);
        }
    });

    // Check-in / check-out auto-validate
    const checkIn = document.getElementById('CheckInDate');
    const checkOut = document.getElementById('CheckOutDate');

    if (checkIn && checkOut) {
        checkIn.addEventListener('change', function () {
            checkOut.setAttribute('min', checkIn.value);
            if (checkOut.value && checkOut.value <= checkIn.value) {
                const d = new Date(checkIn.value);
                d.setDate(d.getDate() + 1);
                checkOut.value = d.toISOString().split('T')[0];
            }
        });
    }

    // Confirm delete dialogs
    const deleteForms = document.querySelectorAll('.form-delete');
    deleteForms.forEach(function (form) {
        form.addEventListener('submit', function (e) {
            if (!confirm('Are you sure you want to delete this record? This action cannot be undone.')) {
                e.preventDefault();
            }
        });
    });

    // Confirm cancel booking
    const cancelForms = document.querySelectorAll('.form-cancel');
    cancelForms.forEach(function (form) {
        form.addEventListener('submit', function (e) {
            if (!confirm('Are you sure you want to cancel this booking?')) {
                e.preventDefault();
            }
        });
    });
});
