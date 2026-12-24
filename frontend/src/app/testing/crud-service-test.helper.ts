import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Type } from '@angular/core';
import { Observable } from 'rxjs';

export interface EndpointTestCase<TService> {
  name: string;
  call: (service: TService) => Observable<any>;
  expectedMethod: 'GET' | 'POST' | 'PUT' | 'DELETE' | 'PATCH';
  expectedUrl: string;
  expectedBody?: any;
  mockResponse?: any;
}

/**
 * Generic reusable test helper for Angular HTTP services.
 * Import this in any *.spec.ts to verify HTTP method, URL, and payload without boilerplate.
 */
export function describeServiceEndpoints<TService>(
  serviceName: string,
  serviceType: Type<TService>,
  cases: EndpointTestCase<TService>[]
): void {
  describe(serviceName, () => {
    let service: TService;
    let httpMock: HttpTestingController;

    beforeEach(() => {
      TestBed.configureTestingModule({
        providers: [provideHttpClient(), provideHttpClientTesting(), serviceType],
      });
      service = TestBed.inject(serviceType);
      httpMock = TestBed.inject(HttpTestingController);
    });

    afterEach(() => {
      httpMock.verify();
    });

    it('should be created', () => {
      expect(service).toBeTruthy();
    });

    for (const tc of cases) {
      it(`should call ${tc.expectedMethod} ${tc.expectedUrl} (${tc.name})`, () => {
        let received: any;
        tc.call(service).subscribe((res) => (received = res));

        const req = httpMock.expectOne(tc.expectedUrl);
        expect(req.request.method).toBe(tc.expectedMethod);

        if (tc.expectedBody !== undefined) {
          expect(req.request.body).toEqual(tc.expectedBody);
        }

        const mockData = tc.mockResponse ?? {};
        req.flush(mockData);
        expect(received).toEqual(mockData);
      });
    }
  });
}
