import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';

class CustomUserTextField extends StatefulWidget {
  const CustomUserTextField({
    super.key,
    required this.controller,
    required this.labelText,
    this.isPassword = false,
    this.suffixIcon,
    this.keyboardType,
    this.borderColor,
    this.width,
    this.hinttext,
  });

  final TextEditingController controller;
  final String labelText;
  final bool isPassword;
  final Widget? suffixIcon;
  final TextInputType? keyboardType;
  final Color? borderColor;
  final double? width;
  final String? hinttext;

  @override
  State<CustomUserTextField> createState() => _CustomUserTextFieldState();
}

class _CustomUserTextFieldState extends State<CustomUserTextField> {
  late bool _obscureText;

  @override
  void initState() {
    super.initState();
    _obscureText = widget.isPassword;
  }

  @override
  Widget build(BuildContext context) {
    final color = widget.borderColor ?? AppColors.primary;
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 6),
      child: SizedBox(
        width: widget.width,
        child: TextFormField(
          keyboardType: widget.keyboardType,
          controller: widget.controller,
          obscureText: _obscureText,
          cursorColor: AppColors.primary,
          cursorHeight: 20,
          style: const TextStyle(color: AppColors.textPrimary, fontSize: 16),
          validator: (value) {
            if (value == null || value.trim().isEmpty) {
              return '${widget.labelText} مطلوب';
            }
            return null;
          },
          decoration: InputDecoration(
            hintText: widget.hinttext,
            labelText: widget.labelText,
            labelStyle: TextStyle(
              color: color,
              fontSize: 16,
              fontWeight: FontWeight.w500,
            ),
            floatingLabelBehavior: FloatingLabelBehavior.always,
            prefixIcon: Icon(
              widget.isPassword
                  ? Icons.lock_outline_rounded
                  : widget.keyboardType == TextInputType.emailAddress
                  ? Icons.alternate_email_rounded
                  : widget.keyboardType == TextInputType.streetAddress
                  ? Icons.location_on_outlined
                  : widget.keyboardType == TextInputType.number
                  ? Icons.credit_card_rounded
                  : Icons.person_outline_rounded,
              size: 21,
            ),
            suffixIcon:
                widget.isPassword
                    ? IconButton(
                      tooltip: _obscureText ? 'Show password' : 'Hide password',
                      icon: Icon(
                        _obscureText ? Icons.visibility_off : Icons.visibility,
                        color: AppColors.textMuted,
                      ),
                      onPressed: () {
                        setState(() {
                          _obscureText = !_obscureText;
                        });
                      },
                    )
                    : widget.suffixIcon,
            focusedBorder: OutlineInputBorder(
              borderRadius: BorderRadius.circular(14),
              borderSide: BorderSide(color: color, width: 1.5),
            ),
          ),
        ),
      ),
    );
  }
}
