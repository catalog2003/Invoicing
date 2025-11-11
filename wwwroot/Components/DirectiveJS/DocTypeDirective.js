angular.module('Invoicing').directive('doctype', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/DocTypeModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openDocTypeModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentDocType = model ? angular.copy(model) : {};
                $('#DocTypeDetailsModal').modal('show');
            };

            // Save
            $scope.DocTypeSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateDocType/' + $scope.currentDocType.id
                    : '/Master/CreateDocType';

                $http.post(url, $scope.currentDocType).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Doc Type Added');
                        $scope.onSuccess();
                        $('#DocTypeDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add doc type');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openDocTypeModal(data);
                };
            }
        }
    };
});
