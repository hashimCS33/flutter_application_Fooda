import 'package:flutter/cupertino.dart';
import 'package:flutter/material.dart';

class CustomAuthBtn extends StatelessWidget {
  const CustomAuthBtn({
    super.key,
    required this.onTap,
    this.text,
    required this.color,
    this.fontsize = 16,
    this.fontweight = FontWeight.w600,
    this.borderColor,
    this.backgroundColor = Colors.transparent,
    this.height = 50,
    this.width,
    this.textColor,
    this.showbroder = true,
    this.icon,
    this.isLoading = false,
  });

  final VoidCallback onTap;
  final String? text;
  final Color color;
  final double fontsize;
  final FontWeight fontweight;
  final Color? borderColor;
  final Color backgroundColor;
  final double height;
  final double? width;
  final Color? textColor;
  final bool showbroder;
  final bool isLoading;
  final Icon? icon;

  @override
  Widget build(BuildContext context) {
    return Container(
      width: width,
      constraints: BoxConstraints(minHeight: height),
      child: OutlinedButton(
        onPressed: onTap,
        style: OutlinedButton.styleFrom(
          foregroundColor: textColor ?? color,
          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
          backgroundColor: backgroundColor,
          side:
              showbroder
                  ? BorderSide(color: borderColor ?? color, width: 1.5)
                  : BorderSide.none,
          shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(14),
          ),
        ),
        child:
            isLoading
                ? CupertinoActivityIndicator(color: textColor ?? color)
                : Text(
                  text ?? '',
                  textAlign: TextAlign.center,
                  style: TextStyle(
                    color: textColor ?? color,
                    fontSize: fontsize,
                    fontWeight: fontweight,
                  ),
                ),
      ),
    );
  }
}
