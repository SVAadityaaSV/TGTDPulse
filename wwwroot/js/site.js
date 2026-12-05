// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
(() => {
  const body = document.body;
  const moodButtons = document.querySelectorAll('[data-mood]');
  const moodStorageKey = 'transport-pulse-mood';
  const savedMood = window.localStorage.getItem(moodStorageKey) || 'calm';

  const setMood = (mood) => {
    body.dataset.mood = mood;
    moodButtons.forEach((button) => button.classList.toggle('is-active', button.dataset.mood === mood));
    window.localStorage.setItem(moodStorageKey, mood);
  };

  moodButtons.forEach((button) => button.addEventListener('click', () => setMood(button.dataset.mood)));
  setMood(savedMood);

  const menu = document.querySelector('.menu-popup');
  const backdrop = document.querySelector('.menu-backdrop');
  const menuOpen = document.querySelector('[data-menu-open]');
  const menuCloseButtons = document.querySelectorAll('[data-menu-close]');

  const setMenu = (open) => {
    if (!menu || !backdrop || !menuOpen) return;
    menu.classList.toggle('is-open', open);
    backdrop.hidden = !open;
    menu.setAttribute('aria-hidden', String(!open));
    menuOpen.setAttribute('aria-expanded', String(open));
    body.classList.toggle('menu-is-open', open);
  };

  menuOpen?.addEventListener('click', () => setMenu(true));
  menuCloseButtons.forEach((button) => button.addEventListener('click', () => setMenu(false)));
  document.addEventListener('keydown', (event) => {
    if (event.key === 'Escape') setMenu(false);
  });

  const taxToggle = document.querySelector('[data-tax-toggle]');
  taxToggle?.addEventListener('click', () => {
    const group = taxToggle.closest('[data-tax-group]');
    const expanded = group.classList.toggle('is-expanded');
    taxToggle.setAttribute('aria-expanded', String(expanded));
  });

  const chartButtons = document.querySelectorAll('[data-chart-target]');
  const chartPanels = document.querySelectorAll('[data-chart]');
  chartButtons.forEach((button) => button.addEventListener('click', () => {
    const target = button.dataset.chartTarget;
    chartButtons.forEach((item) => item.classList.toggle('is-active', item === button));
    chartPanels.forEach((panel) => { panel.hidden = panel.dataset.chart !== target; });
  }));
})();
