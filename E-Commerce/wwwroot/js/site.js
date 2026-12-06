// ==========================================================================
// سكربتات عامة للموقع
// ==========================================================================

// إشعار منبثق بسيط بدون مكتبات خارجية
window.showToast = function (message, type) {
    var stack = document.getElementById("toastStack");
    if (!stack || !message) return;

    var toast = document.createElement("div");
    toast.className = "app-toast " + (type === "error" ? "error" : "success");
    toast.setAttribute("role", type === "error" ? "alert" : "status");

    var icon = document.createElement("span");
    icon.className = "ic";
    icon.innerHTML = type === "error"
        ? '<i class="bi bi-exclamation-octagon-fill"></i>'
        : '<i class="bi bi-check-circle-fill"></i>';

    var msg = document.createElement("span");
    msg.className = "msg";
    msg.textContent = message; // textContent يمنع تفسير النص كـ HTML

    var close = document.createElement("button");
    close.type = "button";
    close.setAttribute("aria-label", "إغلاق");
    close.innerHTML = '<i class="bi bi-x-lg"></i>';

    toast.append(icon, msg, close);
    stack.appendChild(toast);

    var dismiss = function () {
        toast.classList.add("hide");
        setTimeout(function () { toast.remove(); }, 350);
    };
    close.addEventListener("click", dismiss);
    setTimeout(dismiss, 4500);
};

document.addEventListener("DOMContentLoaded", function () {
    // أزرار زيادة/إنقاص الكمية في أي حقل .qty
    document.querySelectorAll("[data-qty]").forEach(function (wrap) {
        var input = wrap.querySelector("input");
        var min = parseInt(input.min || "1", 10);
        var max = parseInt(input.max || "1000", 10);
        wrap.querySelectorAll("[data-step]").forEach(function (btn) {
            btn.addEventListener("click", function () {
                var v = (parseInt(input.value, 10) || min) + parseInt(btn.dataset.step, 10);
                input.value = Math.min(max, Math.max(min, v));
            });
        });
    });

    // معاينة الصورة قبل رفعها
    document.querySelectorAll("[data-image-input]").forEach(function (input) {
        var target = document.querySelector(input.dataset.imageInput);
        input.addEventListener("change", function () {
            var file = input.files && input.files[0];
            if (!file || !target) return;
            var reader = new FileReader();
            reader.onload = function (e) {
                target.innerHTML = "";
                var img = document.createElement("img");
                img.src = e.target.result;
                img.alt = "معاينة";
                target.appendChild(img);
            };
            reader.readAsDataURL(file);
        });
    });

    // إظهار/إخفاء كلمة المرور
    document.querySelectorAll("[data-toggle-password]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            var input = document.querySelector(btn.dataset.togglePassword);
            if (!input) return;
            var show = input.type === "password";
            input.type = show ? "text" : "password";
            btn.innerHTML = show ? '<i class="bi bi-eye-slash"></i>' : '<i class="bi bi-eye"></i>';
        });
    });

    // منع الإرسال المزدوج للفورمات (مثل الضغط مرتين على تأكيد الطلب)
    document.querySelectorAll("form[data-once]").forEach(function (form) {
        form.addEventListener("submit", function () {
            if (window.jQuery && $(form).valid && !$(form).valid()) return;
            var btn = form.querySelector("[type=submit]");
            if (btn) {
                btn.disabled = true;
                btn.innerHTML = '<span class="spinner-border spinner-border-sm"></span> جارٍ المعالجة...';
            }
        });
    });

    // تأكيد قبل الإجراءات الحساسة
    document.querySelectorAll("[data-confirm]").forEach(function (el) {
        el.addEventListener("click", function (e) {
            if (!confirm(el.dataset.confirm)) e.preventDefault();
        });
    });
});
