import 'package:flutter_application_hungray/Features/home/data/model/product_model.dart';

class HomeState {
  final bool isLoading;
  final bool hasError;
  final List<ProductModel> products;
  final int selectedCategory;
  final Set<int> favorites;

  static const List<String> categories = ['All', 'Combo', 'Sliders', 'Classic'];

  const HomeState({
    this.isLoading = true,
    this.hasError = false,
    this.products = const [],
    this.selectedCategory = 0,
    this.favorites = const {},
  });

  /// Products have no category field, so match the category word (without a
  /// plural "s") against the name and description.
  List<ProductModel> get visibleProducts {
    if (selectedCategory == 0) return products;
    final word = categories[selectedCategory].toLowerCase().replaceFirst(
      RegExp(r's$'),
      '',
    );
    return products
        .where((p) => '${p.name} ${p.desc}'.toLowerCase().contains(word))
        .toList();
  }

  HomeState copyWith({
    bool? isLoading,
    bool? hasError,
    List<ProductModel>? products,
    int? selectedCategory,
    Set<int>? favorites,
  }) {
    return HomeState(
      isLoading: isLoading ?? this.isLoading,
      hasError: hasError ?? this.hasError,
      products: products ?? this.products,
      selectedCategory: selectedCategory ?? this.selectedCategory,
      favorites: favorites ?? this.favorites,
    );
  }
}
