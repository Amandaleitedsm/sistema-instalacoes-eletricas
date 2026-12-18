import { Pipe, PipeTransform } from "@angular/core";

@Pipe({
  name: 'moeda'
})

export class CurrencyUtil implements PipeTransform {
  transform(valor: number) {
    return new Intl.NumberFormat('pt-BR', {
      style: 'currency',
      currency: 'BRL'
    }).format(valor);
  }
}
