from django.shortcuts import render
from django.http import Http404

DATA = {
    'omlet': {
        'яйца, шт': 2,
        'молоко, л': 0.1,
        'соль, ч.л.': 0.5,
    },
    'pasta': {
        'макароны, г': 0.3,
        'сыр, г': 0.05,
    },
    'buter': {
        'хлеб, ломтик': 1,
        'колбаса, ломтик': 1,
        'сыр, ломтик': 1,
        'помидор, ломтик': 1,
    },
}

def home_page(request):
    """Главная страница со списком всех рецептов"""
    return render(request, 'calculator/home.html', {
        'recipes': DATA.keys(),
        'title': 'Все рецепты'
    })

def recipe_view(request, dish):
    """Страница конкретного рецепта"""
    dish = dish.lower()
    if dish not in DATA:
        raise Http404(f"Рецепт '{dish}' не найден")
    
    servings = int(request.GET.get('servings', 1))
    recipe = {
        ingredient: amount * servings
        for ingredient, amount in DATA[dish].items()
    }
    
    return render(request, 'calculator/index.html', {
        'recipe': recipe,
        'dish': dish,
        'servings': servings,
        'title': f'Рецепт: {dish}'
    })