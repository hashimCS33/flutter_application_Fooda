import 'package:flutter_application_hungray/Core/Network/api_service.dart';
import 'package:flutter_application_hungray/Features/home/data/model/product_model.dart';
import 'package:flutter_application_hungray/Features/home/data/model/topping_model.dart';
import 'package:flutter_application_hungray/Features/home/data/model/option_model.dart';

class ProductRepo {
  final ApiService _apiServers = ApiService();

  ///get products

  /// Throws on failure so the caller can show an error state.
  Future<List<ProductModel>> getproducts({String? name}) async {
    final response = await _apiServers.get(
      '/products',
      (name != null && name.trim().isNotEmpty) ? {'name': name.trim()} : null,
    );

    return (response['data'] as List)
        .map((product) => ProductModel.fromJson(product))
        .toList();
  }

  ///get toppings (throws on failure)
  Future<List<ToppingModel>> getToppings() async {
    final response = await _apiServers.get('/toppings');

    return (response['data'] as List)
        .map((topping) => ToppingModel.fromJson(topping))
        .toList();
  }

  ///get options (throws on failure)
  Future<List<OptionModel>> getOptions() async {
    final response = await _apiServers.get('/side-options');

    return (response['data'] as List)
        .map((option) => OptionModel.fromJson(option))
        .toList();
  }
}
