import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';

import 'package:ykshocamm/widgets/anasayfa/sayac_karti.dart';

Widget _sayac(DateTime? tarih, Duration kalan) => MaterialApp(
      home: Scaffold(body: SayacKarti(targetDate: tarih, kalanSure: kalan)),
    );

void main() {
  testWidgets('Kalan süreyi gösterir', (tester) async {
    final tarih = DateTime.now().add(const Duration(days: 65));
    await tester.pumpWidget(_sayac(tarih, const Duration(days: 65, hours: 7)));

    expect(find.text('2'), findsOneWidget); // ay
    expect(find.text('5'), findsOneWidget); // gün
    expect(find.text('7'), findsOneWidget); // saat
  });

  testWidgets('Tarih geçtiyse sonsuza kadar yükleniyor göstermez', (tester) async {
    final tarih = DateTime.now().subtract(const Duration(days: 1));
    await tester.pumpWidget(_sayac(tarih, Duration.zero));

    expect(find.byType(CircularProgressIndicator), findsNothing);
    expect(find.text('Yeni sınav tarihi bekleniyor'), findsOneWidget);
  });
}
