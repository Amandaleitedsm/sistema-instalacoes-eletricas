import { Pipe, PipeTransform } from "@angular/core";

@Pipe({
  name: 'dateBr'
})

export class DateUtil implements PipeTransform{
  transform(dataIso: string) {
    if (!dataIso) return '';

    // Cria um objeto de data com a string recebida
    const data = new Date(dataIso);

    // Usa o Intl.DateTimeFormat para formatar no padrão brasileiro de forma nativa
    return new Intl.DateTimeFormat('pt-BR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    }).format(data);
  }
}
