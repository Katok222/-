document.addEventListener('DOMContentLoaded', function() {
  const revealElements = document.querySelectorAll('.reveal');

  function checkReveal() {
    revealElements.forEach((element) => {
      const elementTop = element.getBoundingClientRect().top;
      const windowHeight = window.innerHeight;

      // Если верхняя граница элемента находится в области видимости
      if (elementTop < windowHeight - 100) {
        element.classList.add('reveal_active');
      }
    });
  }

  // Проверяем видимость элементов при загрузке страницы
  checkReveal();

  // Добавляем обработчик события прокрутки с debounce
  let isScrolling;
  window.addEventListener('scroll', () => {
    window.clearTimeout(isScrolling);
    isScrolling = setTimeout(checkReveal, 100);
  }, false);
});
