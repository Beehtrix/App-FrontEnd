// Account menu keyboard support
// ARIA-compliant dropdown with keyboard navigation

document.addEventListener('DOMContentLoaded', function () {
    const accountMenus = document.querySelectorAll('.account-menu');

    accountMenus.forEach(function (menu) {
        const trigger = menu.querySelector('.account-menu__trigger');
        const dropdown = menu.querySelector('.account-menu__dropdown');
        const items = dropdown ? dropdown.querySelectorAll('.account-menu__item') : [];

        if (!trigger || !dropdown || items.length === 0) return;

        let isOpen = false;

        // Open/close functions
        function openDropdown() {
            isOpen = true;
            dropdown.style.opacity = '1';
            dropdown.style.visibility = 'visible';
            dropdown.style.transform = 'translateY(0)';
            trigger.setAttribute('aria-expanded', 'true');
            // Focus first item
            items[0].focus();
        }

        function closeDropdown() {
            isOpen = false;
            dropdown.style.opacity = '0';
            dropdown.style.visibility = 'hidden';
            dropdown.style.transform = 'translateY(-8px)';
            trigger.setAttribute('aria-expanded', 'false');
            trigger.focus();
        }

        // Trigger click
        trigger.addEventListener('click', function (e) {
            e.preventDefault();
            e.stopPropagation();
            if (isOpen) {
                closeDropdown();
            } else {
                openDropdown();
            }
        });

        // Keyboard on trigger - only when trigger has focus
        trigger.addEventListener('keydown', function (e) {
            // Only handle keys when trigger has focus
            if (document.activeElement !== trigger) return;

            if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                if (isOpen) {
                    closeDropdown();
                } else {
                    openDropdown();
                }
            } else if (e.key === 'Escape') {
                closeDropdown();
            } else if (e.key === 'ArrowDown') {
                e.preventDefault();
                openDropdown();
            }
        });

        // Keyboard on dropdown items - only when dropdown is open
        items.forEach(function (item, index) {
            item.addEventListener('keydown', function (e) {
                // Only handle keys when dropdown is open
                if (!isOpen) return;

                if (e.key === 'ArrowDown') {
                    e.preventDefault();
                    const nextIndex = (index + 1) % items.length;
                    items[nextIndex].focus();
                } else if (e.key === 'ArrowUp') {
                    e.preventDefault();
                    const prevIndex = (index - 1 + items.length) % items.length;
                    items[prevIndex].focus();
                } else if (e.key === 'Escape') {
                    closeDropdown();
                } else if (e.key === 'Tab') {
                    // Allow natural tab behavior but close if tabbing out
                    if (e.shiftKey && index === 0) {
                        e.preventDefault();
                        closeDropdown();
                    } else if (!e.shiftKey && index === items.length - 1) {
                        // Let it tab to next element naturally, dropdown will close on blur
                    }
                }
            });
        });

        // Close on outside click
        document.addEventListener('click', function (e) {
            if (!menu.contains(e.target)) {
                closeDropdown();
            }
        });

        // Close on trigger blur (with delay to allow click on dropdown)
        trigger.addEventListener('blur', function () {
            setTimeout(function () {
                if (!dropdown.contains(document.activeElement)) {
                    closeDropdown();
                }
            }, 100);
        });

        // Track open state via trigger's aria-expanded (for initial load)
        const observer = new MutationObserver(function () {
            isOpen = trigger.getAttribute('aria-expanded') === 'true';
        });
        observer.observe(trigger, { attributes: true, attributeFilter: ['aria-expanded'] });
    });
});