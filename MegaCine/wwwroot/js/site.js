// JavaScript para funcionalidades adicionales
document.addEventListener('DOMContentLoaded', function () {
    // Mejora de la experiencia de calificación
    const ratingInputs = document.querySelectorAll('.rating-input .form-check-input');
    ratingInputs.forEach(input => {
        input.addEventListener('change', function () {
            const labels = this.parentElement.parentElement.querySelectorAll('.form-check-label');
            labels.forEach((label, index) => {
                if (index < this.value) {
                    label.classList.add('text-warning');
                    label.classList.remove('text-muted');
                } else {
                    label.classList.remove('text-warning');
                    label.classList.add('text-muted');
                }
            });
        });
    });

    // Validación de formularios
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        form.addEventListener('submit', function (e) {
            const requiredFields = this.querySelectorAll('[required]');
            let valid = true;

            requiredFields.forEach(field => {
                if (!field.value.trim()) {
                    valid = false;
                    field.classList.add('is-invalid');
                } else {
                    field.classList.remove('is-invalid');
                }
            });

            if (!valid) {
                e.preventDefault();
                this.querySelector('.is-invalid').focus();
            }
        });
    });
});