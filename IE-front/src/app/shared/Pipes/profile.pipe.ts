import { Pipe, PipeTransform } from "@angular/core";

@Pipe({
  name: 'profile'
})

export class ProfilePipe implements PipeTransform{
  transform(nome: string) {
    const partes = nome.trim().split(/\s+/);

    if (partes.length === 1) {
      return partes[0][0].toUpperCase();
    }

    return (
      partes[0][0] +
      partes[partes.length - 1][0]
    ).toUpperCase();
  }
}
