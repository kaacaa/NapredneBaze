import { Component } from '@angular/core';
import { NavBtns } from '../nav-btns/nav-btns';

@Component({
  selector: 'app-nav-bar',
  imports: [NavBtns],
  templateUrl: './nav-bar.html',
  styleUrl: './nav-bar.scss',
})
export class NavBar {}
