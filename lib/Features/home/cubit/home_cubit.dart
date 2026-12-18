import 'dart:async';

import 'package:flutter/foundation.dart';
import 'package:flutter_application_hungray/Features/home/cubit/home_states.dart';
import 'package:flutter_application_hungray/Features/home/data/repo/product_repo.dart';
import 'package:flutter_bloc/flutter_bloc.dart';

class HomeCubit extends Cubit<HomeState> {
  HomeCubit() : super(HomeState(favorites: {..._savedFavorites}));

  /// Kept while the app runs, so hearts survive switching tabs. Not persisted.
  static final Set<int> _savedFavorites = {};

  final ProductRepo productRepo = ProductRepo();
  Timer? _debounce;
  int _requestId = 0;
  String? _query;

  Future<void> getProducts({String? name, bool showLoading = true}) async {
    final requestId = ++_requestId;
    _query = name;
    // A silent refresh of a finished list keeps that list if the request fails.
    final keepOnError = !showLoading && !state.isLoading;
    if (showLoading) emit(state.copyWith(isLoading: true, hasError: false));
    try {
      final products = await productRepo.getproducts(name: name);
      // Ignore stale responses (e.g. an older search finishing after a newer one).
      if (isClosed || requestId != _requestId) return;
      emit(
        state.copyWith(isLoading: false, hasError: false, products: products),
      );
    } catch (e) {
      debugPrint(e.toString());
      if (isClosed || requestId != _requestId) return;
      // Reset the flag first so a repeated failure is still reported.
      emit(state.copyWith(hasError: false));
      emit(
        state.copyWith(
          isLoading: false,
          hasError: true,
          products: keepOnError ? state.products : const [],
        ),
      );
    }
  }

  /// Pull to refresh: reloads the current search without the skeleton.
  Future<void> refresh() => getProducts(name: _query, showLoading: false);

  /// Retry after an error.
  Future<void> retry() => getProducts(name: _query);

  void onSearchChanged(String value) {
    _debounce?.cancel();
    _debounce = Timer(const Duration(milliseconds: 400), () {
      getProducts(name: value);
    });
  }

  void selectCategory(int index) {
    emit(state.copyWith(selectedCategory: index));
  }

  void toggleFavorite(int productId) {
    if (!_savedFavorites.remove(productId)) _savedFavorites.add(productId);
    emit(state.copyWith(favorites: {..._savedFavorites}));
  }

  @override
  Future<void> close() {
    _debounce?.cancel();
    return super.close();
  }
}
