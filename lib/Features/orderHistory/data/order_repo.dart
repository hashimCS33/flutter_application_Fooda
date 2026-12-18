import 'package:flutter_application_hungray/Core/Network/api_erorr.dart';
import 'package:flutter_application_hungray/Core/Network/api_service.dart';
import 'order_model.dart';

class OrderRepo {
  final ApiService apiService = ApiService();

  ///Get Order History
  Future<List<OrderModel>> getOrders() async {
    final response = await apiService.get('/orders');
    if (response is ApiErorr) throw response;
    if (response is! Map<String, dynamic>) {
      throw ApiErorr(message: 'Invalid order history response');
    }
    return OrderHistoryResponse.fromJson(response).orders;
  }
}
