document.addEventListener("DOMContentLoaded", function () {
    var buttons = document.querySelectorAll(".menu-category-pill");
    var items = document.querySelectorAll(".menu-filter-item");

    buttons.forEach(function (button) {
        button.addEventListener("click", function () {
            var selectedCategory = button.getAttribute("data-filter");

            items.forEach(function (item) {
                var matches = selectedCategory === "all" ||
                    item.getAttribute("data-category") === selectedCategory;

                item.classList.toggle("d-none", !matches);
            });

            buttons.forEach(function (otherButton) {
                var isSelected = otherButton === button;
                otherButton.classList.toggle("active", isSelected);
                otherButton.setAttribute("aria-pressed", isSelected);
            });
        });
    });
});