import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Component } from '@angular/core';
import { CardComponent } from './card.component';

@Component({
  selector: 'app-host-component',
  template: `
    <app-card [text]="cardText" [class]="'custom-class'">
      <p>Projected Content</p>
    </app-card>
  `,
})
class TestHostComponent {
  cardText = 'Test Card';
}

describe('CardComponent', () => {
  let component: CardComponent;
  let fixture: ComponentFixture<CardComponent>;
  let hostFixture: ComponentFixture<TestHostComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [CardComponent],
      declarations: [TestHostComponent], // Host component to test content projection
    });
    fixture = TestBed.createComponent(CardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();

    hostFixture = TestBed.createComponent(TestHostComponent);
    hostFixture.detectChanges();
  });

  it('should create the card component', () => {
    expect(component).toBeTruthy();
  });

  it('should bind the text input', () => {
    component.text = 'Sample Text';
    fixture.detectChanges();
    const textElement = fixture.nativeElement.querySelector('ng-container');
    expect(textElement.textContent).toContain('Sample Text');
  });

  it('should project content', () => {
    const projectedContent = hostFixture.nativeElement.querySelector('p');
    expect(projectedContent.textContent).toBe('Projected Content');
  });

  it('should apply the custom class', () => {
    const cardElement = hostFixture.nativeElement.querySelector('div');
    expect(cardElement.classList).toContain('custom-class');
  });
});
