import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/Features/auth/cubit/profile_cubit.dart';
import 'package:flutter_application_hungray/Features/auth/cubit/profile_states.dart';
import 'package:flutter_application_hungray/Features/checkout/cubit/checkout_cubit.dart';
import 'package:flutter_application_hungray/Features/checkout/widgets/order_details-widget.dart';
import 'package:flutter_application_hungray/shared/custom_button.dart';
import 'package:flutter_application_hungray/shared/custom_snack.dart';
import 'package:flutter_application_hungray/shared/custom_text.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:gap/gap.dart';
import 'package:shimmer/shimmer.dart';

class CheckoutView extends StatelessWidget {
  const CheckoutView({super.key, required this.totalpric});
  final String totalpric;

  @override
  Widget build(BuildContext context) {
    return MultiBlocProvider(
      providers: [
        BlocProvider(create: (_) => ProfileCubit()..refresh()),
        BlocProvider(create: (_) => CheckoutCubit()),
      ],
      child: BlocListener<ProfileCubit, ProfileState>(
        listenWhen: (p, c) => c.message != null,
        listener: (context, state) {
          ScaffoldMessenger.of(
            context,
          ).showSnackBar(CustomSnackBar(state.message!));
        },
        child: Builder(builder: _buildScaffold),
      ),
    );
  }

  Widget _buildScaffold(BuildContext context) {
    final cubit = context.read<CheckoutCubit>();
    final selectedPaymentMethod = context.watch<CheckoutCubit>().state;
    final userModel = context.watch<ProfileCubit>().state.user;
    return Scaffold(
      appBar: AppBar(
        title: const Text('Checkout'),
        leading: IconButton(
          icon: Icon(Icons.arrow_back),
          onPressed: () => Navigator.pop(context),
        ),
      ),
      body: Padding(
        padding: EdgeInsets.symmetric(
          horizontal: ((MediaQuery.sizeOf(context).width - 560) / 2).clamp(
            20.0,
            double.infinity,
          ),
        ),
        child: SingleChildScrollView(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              CustomText(
                text: 'Order Summary',
                fontweight: FontWeight.w700,
                fontsize: 20,
              ),
              Gap(10),
              OrderDetailsWidget(
                order: totalpric,
                taxes: '3.5',
                deliveryFees: '40.33',
                total: (double.parse(totalpric) + 3.5 + 40.33).toStringAsFixed(
                  2,
                ),
                estimatedTime: '15–30 min',
              ),
              Gap(24),
              CustomText(
                text: 'Payment Method',
                fontweight: FontWeight.w700,
                fontsize: 20,
              ),
              Gap(20),

              ///Cash on Delivery
              ListTile(
                onTap: () => cubit.selectPayment('cash'),
                shape: RoundedRectangleBorder(
                  borderRadius: BorderRadius.circular(AppRadius.card),
                ),
                contentPadding: EdgeInsets.symmetric(
                  vertical: 8,
                  horizontal: 16,
                ),
                tileColor:
                    selectedPaymentMethod == 'cash'
                        ? AppColors.primary
                        : AppColors.textMuted,
                leading: Image.asset('assets/icons/cash.png', width: 40),
                title: CustomText(
                  text: 'Cash on Delivery',
                  fontweight: FontWeight.w400,
                  fontsize: 16,
                  color: Colors.white,
                ),
                trailing: Radio<String>(
                  activeColor: Colors.white,
                  value: 'cash',
                  groupValue: selectedPaymentMethod,
                  onChanged: (value) => cubit.selectPayment(value!),
                ),
              ),
              Gap(10),

              //Debit/Credit Card
              userModel?.visa == null
                  ? SizedBox.shrink()
                  : ListTile(
                    onTap: () => cubit.selectPayment('Visa'),
                    shape: RoundedRectangleBorder(
                      borderRadius: BorderRadius.circular(AppRadius.card),
                    ),
                    contentPadding: EdgeInsets.symmetric(
                      vertical: 2,
                      horizontal: 16,
                    ),
                    tileColor:
                        selectedPaymentMethod == 'Visa'
                            ? AppColors.primary
                            : AppColors.textMuted,
                    leading: Image.asset(
                      'assets/icons/visa.png',
                      width: 40,
                      color: Colors.white,
                    ),
                    title: CustomText(
                      text: 'Debit/Credit Card',
                      fontweight: FontWeight.w400,
                      fontsize: 16,
                      color: Colors.white,
                    ),

                    subtitle: SizedBox(
                      child: Shimmer.fromColors(
                        enabled: !MediaQuery.disableAnimationsOf(context),
                        baseColor: Colors.white,
                        highlightColor: Colors.white70,
                        period: Duration(seconds: 2),

                        child: CustomText(
                          text:
                              userModel?.visa ??
                              '**** **** 1234   Visa, MasterCard, Amex',
                          fontweight: FontWeight.w400,
                          fontsize: 12,
                          color: Colors.white,
                        ),
                      ),
                    ),
                    trailing: Radio<String>(
                      activeColor: Colors.white,
                      value: 'Visa',
                      groupValue: selectedPaymentMethod,
                      onChanged: (value) => cubit.selectPayment(value!),
                    ),
                  ),
              Gap(5),
              Row(
                children: [
                  Checkbox(
                    activeColor: AppColors.primary,
                    checkColor: Colors.white,
                    value: true,
                    onChanged: (value) {},
                  ),
                  Expanded(
                    child: CustomText(
                      text: 'Save this card for future payments',
                      fontweight: FontWeight.w400,
                      fontsize: 14,
                      color: AppColors.textMuted,
                    ),
                  ),
                ],
              ),
              Gap(24),
            ],
          ),
        ),
      ),

      bottomNavigationBar: SafeArea(
        top: false,
        child: ColoredBox(
          color: AppColors.surface,
          child: Padding(
            padding: const EdgeInsets.symmetric(horizontal: 20, vertical: 15),
            child: Wrap(
              alignment: WrapAlignment.spaceBetween,
              crossAxisAlignment: WrapCrossAlignment.center,
              spacing: 12,
              runSpacing: 8,
              children: [
                Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    CustomText(
                      text: 'Total ',
                      color: AppColors.textMuted,
                      fontweight: FontWeight.bold,
                      fontsize: 18,
                    ),
                    CustomText(
                      text:
                          '\$ ${(double.parse(totalpric) + 3.5 + 40.33).toStringAsFixed(2)}',
                      fontweight: FontWeight.bold,
                      fontsize: 24,
                    ),
                  ],
                ),
                CustomButton(
                  text: 'Pay Now',
                  height: 55,
                  onPressed: () {
                    showDialog(
                      context: context,
                      builder: (hashim) {
                        return Dialog(
                          insetPadding: const EdgeInsets.all(20),
                          shape: RoundedRectangleBorder(
                            borderRadius: BorderRadius.circular(20),
                          ),
                          backgroundColor: Colors.white,
                          child: SingleChildScrollView(
                            padding: const EdgeInsets.symmetric(
                              horizontal: 24,
                              vertical: 30,
                            ),
                            child: Column(
                              mainAxisSize: MainAxisSize.min,
                              mainAxisAlignment: MainAxisAlignment.center,
                              children: [
                                Container(
                                  height: 64,
                                  width: 64,
                                  decoration: BoxDecoration(
                                    color: AppColors.primary,
                                    shape: BoxShape.circle,
                                  ),
                                  child: const Icon(
                                    Icons.check,
                                    color: Colors.white,
                                    size: 36,
                                  ),
                                ),
                                const Gap(24),
                                const CustomText(
                                  text: 'Success!',
                                  fontweight: FontWeight.bold,
                                  fontsize: 22,
                                  color: AppColors.primary,
                                ),
                                const Gap(16),
                                Text(
                                  'Your payment was successful. A receipt for this purchase has been sent to your email.',
                                  textAlign: TextAlign.center,
                                  style: TextStyle(
                                    color: AppColors.textMuted,
                                    fontSize: 13,
                                    height: 1.5,
                                  ),
                                ),
                                const Gap(30),
                                SizedBox(
                                  width: double.infinity,
                                  child: CustomButton(
                                    text: 'Close',
                                    onPressed: () {
                                      Navigator.pop(context);
                                    },
                                  ),
                                ),
                              ],
                            ),
                          ),
                        );
                      },
                    );
                  },
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }
}
